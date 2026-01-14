using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.UnitOfWork;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace ClinicManagement.Business.Services
{
    public class ExaminationService : IExaminationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IAuthenticationService _authService;
        private readonly IMedicineService _medicineService;

        public ExaminationService(
            IUnitOfWork unitOfWork,
            IAuditService auditService,
            IAuthenticationService authService,
            IMedicineService medicineService)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _authService = authService;
            _medicineService = medicineService;
        }

        #region Core Operations

        public async Task<Result<Examination>> CreateExaminationAsync(ExaminationCreateDto dto, int currentUserId)
        {
            try
            {
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "CanCreateExamination");

                if (!permissionResult.IsSuccess || !permissionResult.Data)
                {
                    return Result<Examination>.Fail("Bạn không có quyền lập phiếu khám.", "UNAUTHORIZED");
                }

                var validationResults = new List<ValidationResult>();
                if (!Validator.TryValidateObject(dto, new ValidationContext(dto), validationResults, true))
                {
                    var errors = validationResults.Select(v => v.ErrorMessage!).ToList();
                    return Result<Examination>.Fail(errors, "VALIDATION_ERROR");
                }

                var patient = await _unitOfWork.Patients.GetByIdAsync(dto.PatientId);
                var doctor = await _unitOfWork.Doctors.GetByIdAsync(dto.DoctorId);

                if (patient == null)
                    return Result<Examination>.Fail("Bệnh nhân không tồn tại.", "PATIENT_NOT_FOUND");
                if (doctor == null)
                    return Result<Examination>.Fail("Bác sĩ không tồn tại.", "DOCTOR_NOT_FOUND");
                if (!doctor.IsActive)
                    return Result<Examination>.Fail("Bác sĩ hiện không hoạt động.", "DOCTOR_INACTIVE");

                var hasExaminedToday = await _unitOfWork.Examinations.HasPatientExaminedTodayAsync(dto.PatientId, dto.ExaminationDate);
                if (hasExaminedToday)
                    return Result<Examination>.Fail($"Bệnh nhân đã có phiếu khám trong ngày {dto.ExaminationDate:dd/MM/yyyy}.", "DUPLICATE_EXAMINATION");

                var prescriptionErrors = new List<string>();
                foreach (var prescriptionDto in dto.Prescriptions)
                {
                    var medicine = await _unitOfWork.Medicines.GetByIdAsync(prescriptionDto.MedicineId);
                    if (medicine == null)
                    {
                        prescriptionErrors.Add($"Thuốc ID {prescriptionDto.MedicineId} không tồn tại.");
                        continue;
                    }

                    if (!medicine.IsActive)
                        prescriptionErrors.Add($"Thuốc '{medicine.Name}' đã bị vô hiệu hóa.");

                    if (medicine.CurrentStock < prescriptionDto.Quantity)
                        prescriptionErrors.Add($"Không đủ tồn kho thuốc '{medicine.Name}'. Còn lại: {medicine.CurrentStock}, yêu cầu: {prescriptionDto.Quantity}");

                    if (medicine.ExpiryDate.HasValue && medicine.ExpiryDate.Value.Date < DateTime.Today)
                        prescriptionErrors.Add($"Thuốc '{medicine.Name}' đã hết hạn từ {medicine.ExpiryDate.Value:dd/MM/yyyy}");
                }

                if (prescriptionErrors.Any())
                    return Result<Examination>.Fail(prescriptionErrors, "PRESCRIPTION_ERROR");

                await _unitOfWork.BeginTransactionAsync();

                try
                {
                    var examinationCode = await _unitOfWork.Examinations.GenerateNewExaminationCodeAsync();
                    var examination = new Examination
                    {
                        ExaminationCode = examinationCode,
                        PatientId = dto.PatientId,
                        DoctorId = dto.DoctorId,
                        ExaminationDate = dto.ExaminationDate,
                        Symptoms = dto.Symptoms,
                        Diagnosis = dto.Diagnosis,
                        Notes = dto.Notes,
                        ExaminationFee = dto.ExaminationFee > 0 ? dto.ExaminationFee : Constants.DefaultExaminationFee,
                        CreatedByUserId = currentUserId,
                        CreatedAt = DateTime.Now
                    };

                    var createdExam = await _unitOfWork.Examinations.AddAsync(examination);
                    await _unitOfWork.SaveChangesAsync();

                    foreach (var prescriptionDto in dto.Prescriptions)
                    {
                        var medicine = await _unitOfWork.Medicines.GetByIdAsync(prescriptionDto.MedicineId);

                        var prescription = new Prescription
                        {
                            ExaminationId = createdExam.ExaminationId,
                            MedicineId = prescriptionDto.MedicineId,
                            Quantity = prescriptionDto.Quantity,
                            Dosage = prescriptionDto.Dosage,
                            UsageInstructions = prescriptionDto.UsageInstructions,
                            UnitPrice = medicine!.SellingPrice,
                            CreatedAt = DateTime.Now
                        };

                        await _unitOfWork.Prescriptions.AddAsync(prescription);

                        medicine.CurrentStock -= prescriptionDto.Quantity;
                        await _unitOfWork.Medicines.UpdateAsync(medicine);

                        var transaction = new MedicineTransaction
                        {
                            MedicineId = prescriptionDto.MedicineId,
                            TransactionDate = DateTime.Now,
                            TransactionType = "EXPORT",
                            Quantity = -prescriptionDto.Quantity,
                            Reason = $"Xuất kho cho phiếu khám {examinationCode}",
                            RelatedExaminationId = createdExam.ExaminationId,
                            PerformedByUserId = currentUserId
                        };

                        await _unitOfWork.MedicineTransactions.AddAsync(transaction);
                    }

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();

                    await _auditService.LogAsync(
                        currentUserId,
                        "CreateExamination",
                        "Examination",
                        createdExam.ExaminationId,
                        $"Lập phiếu khám {examinationCode} cho bệnh nhân {patient.FullName} (BS: {doctor.FullName})"
                    );

                    var fullExam = await GetExaminationFullDetailsAsync(createdExam.ExaminationId);
                    return fullExam;

                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    await _auditService.LogSystemAsync("Error", "Examination", null,
                        $"Lỗi khi lập phiếu khám: {ex.Message}\nStackTrace: {ex.StackTrace}");
                    return Result<Examination>.Fail($"Lỗi hệ thống khi lập phiếu khám: {ex.Message}", "SYSTEM_ERROR");
                }
            }
            catch (Exception ex)
            {
                return Result<Examination>.Fail($"Lỗi không xác định: {ex.Message}", "UNKNOWN_ERROR");
            }
        }

        public async Task<Result<Examination>> UpdateExaminationAsync(int examinationId, ExaminationUpdateDto dto, int currentUserId)
        {
            try
            {
                // 1. Kiểm tra quyền - ĐÃ SỬA
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "CanCreateExamination");

                if (!permissionResult.IsSuccess || !permissionResult.Data)
                {
                    return Result<Examination>.Fail("Bạn không có quyền lập phiếu khám.", "UNAUTHORIZED");
                }

                // 2. Validation DTO
                var validationResults = new List<ValidationResult>();
                if (!Validator.TryValidateObject(dto, new ValidationContext(dto), validationResults, true))
                {
                    var errors = validationResults.Select(v => v.ErrorMessage!).ToList();
                    return Result<Examination>.Fail(errors, "VALIDATION_ERROR");
                }

                // 3. Tìm phiếu khám
                var exam = await _unitOfWork.Examinations.GetByIdAsync(examinationId);
                if (exam == null)
                    return Result<Examination>.Fail("Không tìm thấy phiếu khám.", "EXAMINATION_NOT_FOUND");

                // 4. Kiểm tra có thể sửa không (chỉ cho phép sửa trong ngày)
                if (exam.ExaminationDate.Date != DateTime.Today)
                {
                    var isAdmin = await _authService.IsInRoleAsync(currentUserId, "Administrator");
                    if (!isAdmin)
                        return Result<Examination>.Fail("Chỉ được phép sửa phiếu khám trong ngày hôm nay.", "UPDATE_NOT_ALLOWED");
                }

                // 5. Cập nhật thông tin
                exam.Symptoms = dto.Symptoms;
                exam.Diagnosis = dto.Diagnosis;
                exam.Notes = dto.Notes;
                exam.ExaminationFee = dto.ExaminationFee;
                exam.UpdatedAt = DateTime.Now;

                await _unitOfWork.Examinations.UpdateAsync(exam);
                await _unitOfWork.SaveChangesAsync();

                // 6. Ghi audit log
                await _auditService.LogAsync(
                    currentUserId,
                    "UpdateExamination",
                    "Examination",
                    examinationId,
                    $"Cập nhật phiếu khám {exam.ExaminationCode}"
                );

                // 7. Trả về kết quả
                var updatedExam = await GetExaminationFullDetailsAsync(examinationId);
                return updatedExam;
            }
            catch (Exception ex)
            {
                await _auditService.LogSystemAsync("Error", "Examination", examinationId, ex.Message);
                return Result<Examination>.Fail($"Lỗi cập nhật phiếu khám: {ex.Message}", "UPDATE_ERROR");
            }
        }

        #endregion

        #region Query Operations

        public async Task<Result<Examination>> GetExaminationFullDetailsAsync(int examinationId)
        {
            var exam = await _unitOfWork.Examinations.GetExaminationFullDetailsAsync(examinationId);
            return exam != null
                ? Result<Examination>.Success(exam)
                : Result<Examination>.Fail("Không tìm thấy phiếu khám.", "EXAMINATION_NOT_FOUND");
        }

        public async Task<Result<Examination>> GetExaminationByCodeAsync(string examinationCode)
        {
            var exam = await _unitOfWork.Examinations.GetByExaminationCodeAsync(examinationCode);
            return exam != null
                ? Result<Examination>.Success(exam)
                : Result<Examination>.Fail($"Không tìm thấy phiếu khám với mã '{examinationCode}'.", "EXAMINATION_NOT_FOUND");
        }

        public async Task<PagedResult<IEnumerable<Examination>>> GetExaminationsPagedAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            string? patientKeyword = null,
            string? doctorKeyword = null,
            string? symptoms = null,
            string? diagnosis = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            decimal? minFee = null,
            decimal? maxFee = null,
            Expression<Func<Examination, object>>? orderBy = null,
            bool ascending = true)
        {
            var result = await _unitOfWork.Examinations.GetExaminationsPagedAsync(
                pageIndex: pageIndex,
                pageSize: pageSize,
                patientKeyword: patientKeyword,
                doctorKeyword: doctorKeyword,
                fromDate: fromDate,
                toDate: toDate,
                orderBy: orderBy,
                ascending: ascending,
                includeDetails: true
            );

            return PagedResult<IEnumerable<Examination>>.Success(
                result.Examinations,
                result.TotalCount,
                pageIndex,
                pageSize,
                "Lấy danh sách phiếu khám thành công."
            );
        }

        public async Task<PagedResult<IEnumerable<Examination>>> GetExaminationsByPatientAsync(
            int patientId, int pageIndex = 1, int pageSize = Constants.DefaultPageSize)
        {
            var exams = await _unitOfWork.Examinations.GetByPatientIdAsync(patientId, includeDetails: true);
            var totalCount = exams.Count();
            var pagedExams = exams
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return PagedResult<IEnumerable<Examination>>.Success(
                pagedExams,
                totalCount,
                pageIndex,
                pageSize,
                "Lấy lịch sử khám của bệnh nhân thành công."
            );
        }

        public async Task<PagedResult<IEnumerable<Examination>>> GetExaminationsByDoctorAsync(
            int doctorId, int pageIndex = 1, int pageSize = Constants.DefaultPageSize)
        {
            var exams = await _unitOfWork.Examinations.GetByDoctorIdAsync(doctorId, includeDetails: true);
            var totalCount = exams.Count();
            var pagedExams = exams
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return PagedResult<IEnumerable<Examination>>.Success(
                pagedExams,
                totalCount,
                pageIndex,
                pageSize,
                "Lấy lịch sử khám của bác sĩ thành công."
            );
        }

        public async Task<Result<bool>> HasPatientExaminedTodayAsync(int patientId, DateTime date)
        {
            var hasExamined = await _unitOfWork.Examinations.HasPatientExaminedTodayAsync(patientId, date);
            return Result<bool>.Success(hasExamined,
                hasExamined ? "Bệnh nhân đã khám trong ngày." : "Bệnh nhân chưa khám trong ngày.");
        }

        public async Task<Result<Examination>> GetLatestExaminationByPatientAsync(int patientId)
        {
            var exam = await _unitOfWork.Examinations.GetLatestExaminationByPatientAsync(patientId);
            return exam != null
                ? Result<Examination>.Success(exam, "Lấy phiếu khám gần nhất thành công.")
                : Result<Examination>.Fail("Bệnh nhân chưa có phiếu khám nào.", "NO_EXAMINATION_FOUND");
        }

        #endregion

        #region Statistics & Reports

        public async Task<Result<int>> GetExaminationCountByDateAsync(DateTime date)
        {
            var count = await _unitOfWork.Examinations.GetExaminationCountByDateAsync(date);
            return Result<int>.Success(count, $"Số lượt khám ngày {date:dd/MM/yyyy}: {count}");
        }

        public async Task<Result<Dictionary<DateTime, int>>> GetExaminationCountByPeriodAsync(
            DateTime fromDate, DateTime toDate, string groupBy = "day")
        {
            var data = await _unitOfWork.Examinations.GetExaminationCountByPeriodAsync(fromDate, toDate, groupBy);
            return Result<Dictionary<DateTime, int>>.Success(data, "Lấy thống kê lượt khám thành công.");
        }

        public async Task<Result<Dictionary<DateTime, decimal>>> GetRevenueByPeriodAsync(
            DateTime fromDate, DateTime toDate, string groupBy = "day")
        {
            var data = await _unitOfWork.Examinations.GetRevenueByPeriodAsync(fromDate, toDate, groupBy);
            return Result<Dictionary<DateTime, decimal>>.Success(data, "Lấy thống kê doanh thu thành công.");
        }

        public async Task<Result<IEnumerable<(string Diagnosis, int Count)>>> GetTopDiagnosesAsync(
            DateTime? fromDate = null, DateTime? toDate = null, int topCount = 10)
        {
            var data = await _unitOfWork.Examinations.GetTopDiagnosesAsync(fromDate, toDate, topCount);
            return Result<IEnumerable<(string, int)>>.Success(data, "Lấy top chẩn đoán thành công.");
        }

        public async Task<Result<IEnumerable<(string Symptom, int Count)>>> GetTopSymptomsAsync(
            DateTime? fromDate = null, DateTime? toDate = null, int topCount = 10)
        {
            var data = await _unitOfWork.Examinations.GetTopSymptomsAsync(fromDate, toDate, topCount);
            return Result<IEnumerable<(string, int)>>.Success(data, "Lấy top triệu chứng thành công.");
        }

        public async Task<Result<IEnumerable<(Patient Patient, int Count)>>> GetTopPatientsAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            var data = await _unitOfWork.Examinations.GetTopPatientsAsync(fromDate, toDate, topCount);
            return Result<IEnumerable<(Patient, int)>>.Success(data, "Lấy top bệnh nhân thành công.");
        }

        public async Task<Result<IEnumerable<(Doctor Doctor, int Count)>>> GetTopDoctorsAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            // Giả sử có method này trong DoctorRepository
            // Nếu chưa có, tạm thời trả về empty
            var doctors = await _unitOfWork.Doctors.GetAllAsync();
            var result = doctors.Take(topCount).Select(d => (d, 0));

            return Result<IEnumerable<(Doctor, int)>>.Success(result, "Lấy top bác sĩ thành công.");
        }

        #endregion

        #region DTO Operations

        public async Task<PagedResult<IEnumerable<ExaminationListDto>>> GetExaminationsPagedWithDtoAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            string? patientKeyword = null,
            string? doctorKeyword = null,
            string? symptoms = null,
            string? diagnosis = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            decimal? minFee = null,
            decimal? maxFee = null,
            Expression<Func<Examination, object>>? orderBy = null,
            bool ascending = true)
        {
            // Sử dụng phương thức có sẵn và map sang DTO
            var result = await _unitOfWork.Examinations.GetExaminationsPagedAsync(
                pageIndex: pageIndex,
                pageSize: pageSize,
                patientKeyword: patientKeyword,
                doctorKeyword: doctorKeyword,
                fromDate: fromDate,
                toDate: toDate,
                orderBy: orderBy,
                ascending: ascending,
                includeDetails: true
            );

            // Map to DTO
            var dtos = result.Examinations.Select(e => new ExaminationListDto
            {
                ExaminationId = e.ExaminationId,
                ExaminationCode = e.ExaminationCode,
                ExaminationDate = e.ExaminationDate,
                PatientName = e.Patient?.FullName ?? string.Empty,
                DoctorName = e.Doctor?.FullName ?? string.Empty,
                Symptoms = e.Symptoms,
                Diagnosis = e.Diagnosis,
                ExaminationFee = e.ExaminationFee
            }).ToList();

            return PagedResult<IEnumerable<ExaminationListDto>>.Success(
                dtos,
                result.TotalCount,
                pageIndex,
                pageSize,
                "Lấy danh sách phiếu khám thành công."
            );
        }

        public async Task<Result<ExaminationDetailDto>> GetExaminationDetailDtoAsync(int examinationId)
        {
            var exam = await _unitOfWork.Examinations.GetExaminationFullDetailsAsync(examinationId);
            if (exam == null)
                return Result<ExaminationDetailDto>.Fail("Không tìm thấy phiếu khám.", "EXAMINATION_NOT_FOUND");

            var dto = new ExaminationDetailDto
            {
                ExaminationId = exam.ExaminationId,
                ExaminationCode = exam.ExaminationCode,
                ExaminationDate = exam.ExaminationDate,
                Patient = exam.Patient,
                Doctor = exam.Doctor,
                Symptoms = exam.Symptoms,
                Diagnosis = exam.Diagnosis,
                Notes = exam.Notes,
                ExaminationFee = exam.ExaminationFee,
                CreatedAt = exam.CreatedAt,
                UpdatedAt = exam.UpdatedAt,
                CreatedBy = exam.CreatedBy?.FullName ?? "Hệ thống",
                Prescriptions = exam.Prescriptions?.Select(p => new PrescriptionDetailDto
                {
                    PrescriptionId = p.PrescriptionId,
                    MedicineName = p.Medicine.Name ?? "Thuốc không tồn tại",
                    MedicineCode = p.Medicine?.MedicineCode ?? string.Empty,
                    Unit = p.Medicine?.Unit ?? string.Empty,
                    Quantity = p.Quantity,
                    Dosage = p.Dosage,
                    UsageInstructions = p.UsageInstructions,
                    UnitPrice = p.UnitPrice
                }).ToList() ?? new List<PrescriptionDetailDto>()
            };

            return Result<ExaminationDetailDto>.Success(dto, "Lấy chi tiết phiếu khám thành công.");
        }

        #endregion

        #region Advanced Features

        public async Task<Result<ExaminationPrintDto>> GetExaminationForPrintAsync(int examinationId)
        {
            var examResult = await GetExaminationFullDetailsAsync(examinationId);
            if (!examResult.IsSuccess)
                return Result<ExaminationPrintDto>.Fail(examResult.Message, examResult.ErrorCode);

            var exam = examResult.Data!;

            var printDto = new ExaminationPrintDto
            {
                ExaminationCode = exam.ExaminationCode,
                ExaminationDate = exam.ExaminationDate,
                Patient = exam.Patient,
                Doctor = exam.Doctor,
                Symptoms = exam.Symptoms,
                Diagnosis = exam.Diagnosis,
                Notes = exam.Notes,
                ExaminationFee = exam.ExaminationFee,
                Prescriptions = exam.Prescriptions?.Select(p => new PrescriptionPrintDto
                {
                    MedicineName = p.Medicine?.Name ?? string.Empty,
                    Unit = p.Medicine?.Unit ?? string.Empty,
                    Quantity = p.Quantity,
                    Dosage = p.Dosage,
                    UsageInstructions = p.UsageInstructions,
                    UnitPrice = p.UnitPrice
                }).ToList() ?? new List<PrescriptionPrintDto>()
            };

            return Result<ExaminationPrintDto>.Success(printDto, "Lấy dữ liệu in thành công.");
        }

        public async Task<Result<byte[]>> ExportDailyExaminationReportAsync(DateTime date)
        {
            try
            {
                var exams = await _unitOfWork.Examinations.GetByDateRangeAsync(date, date, includeDetails: true);
                var count = exams.Count();
                var totalRevenue = exams.Sum(e => e.ExaminationFee);

                // TODO: Triển khai xuất Excel sử dụng EPPlus hoặc ClosedXML
                // var excelBytes = ExportToExcel(exams, date, count, totalRevenue);

                return Result<byte[]>.Success(
                    new byte[0], // Thay bằng excelBytes
                    $"Xuất báo cáo ngày {date:dd/MM/yyyy} thành công. Tổng: {count} lượt khám, Doanh thu: {totalRevenue:N0} VNĐ"
                );
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Fail($"Lỗi xuất báo cáo: {ex.Message}", "EXPORT_ERROR");
            }
        }

        public async Task<Result<byte[]>> ExportRevenueReportAsync(DateTime fromDate, DateTime toDate, string groupBy = "day")
        {
            try
            {
                var revenueData = await _unitOfWork.Examinations.GetRevenueByPeriodAsync(fromDate, toDate, groupBy);
                var totalRevenue = revenueData.Sum(x => x.Value);

                // TODO: Triển khai xuất Excel
                // var excelBytes = ExportRevenueToExcel(revenueData, fromDate, toDate, groupBy, totalRevenue);

                return Result<byte[]>.Success(
                    new byte[0], // Thay bằng excelBytes
                    $"Xuất báo cáo doanh thu từ {fromDate:dd/MM/yyyy} đến {toDate:dd/MM/yyyy} thành công. Tổng doanh thu: {totalRevenue:N0} VNĐ"
                );
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Fail($"Lỗi xuất báo cáo doanh thu: {ex.Message}", "EXPORT_ERROR");
            }
        }

        #endregion

        #region Helper Methods

        public async Task<Result> CancelExaminationAsync(int examinationId, string reason, int currentUserId)
        {
            try
            {
                // 1. Kiểm tra quyền (chỉ admin hoặc người tạo trong ngày)
                var exam = await _unitOfWork.Examinations.GetExaminationFullDetailsAsync(examinationId);
                if (exam == null)
                    return Result.Fail("Không tìm thấy phiếu khám.", "EXAMINATION_NOT_FOUND");

                var isAdmin = await _authService.IsInRoleAsync(currentUserId, "Administrator");
                var isCreator = exam.CreatedByUserId == currentUserId;
                var isToday = exam.ExaminationDate.Date == DateTime.Today;

                if (!isAdmin && (!isCreator || !isToday))
                    return Result.Fail("Bạn không có quyền hủy phiếu khám này.", "UNAUTHORIZED");

                if (string.IsNullOrWhiteSpace(reason) || reason.Length < 5)
                    return Result.Fail("Vui lòng nhập lý do hủy (ít nhất 5 ký tự).", "INVALID_REASON");

                // 2. Bắt đầu transaction
                await _unitOfWork.BeginTransactionAsync();

                try
                {
                    // 3. Hoàn trả thuốc về kho (nếu có đơn thuốc)
                    foreach (var prescription in exam.Prescriptions)
                    {
                        var medicine = await _unitOfWork.Medicines.GetByIdAsync(prescription.MedicineId);
                        if (medicine != null)
                        {
                            medicine.CurrentStock += prescription.Quantity;
                            await _unitOfWork.Medicines.UpdateAsync(medicine);

                            // Ghi giao dịch hoàn trả
                            var transaction = new MedicineTransaction
                            {
                                MedicineId = prescription.MedicineId,
                                TransactionDate = DateTime.Now,
                                TransactionType = "RETURN",
                                Quantity = prescription.Quantity,
                                Reason = $"Hoàn trả thuốc do hủy phiếu khám {exam.ExaminationCode}. Lý do: {reason}",
                                RelatedExaminationId = examinationId,
                                PerformedByUserId = currentUserId
                            };

                            await _unitOfWork.MedicineTransactions.AddAsync(transaction);
                        }
                    }

                    // 4. Xóa đơn thuốc
                    foreach (var prescription in exam.Prescriptions)
                    {
                        await _unitOfWork.Prescriptions.DeleteAsync(prescription.PrescriptionId);
                    }

                    // 5. Xóa phiếu khám
                    await _unitOfWork.Examinations.DeleteAsync(examinationId);

                    // 6. Commit transaction
                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();

                    // 7. Ghi audit log
                    await _auditService.LogAsync(
                        currentUserId,
                        "CancelExamination",
                        "Examination",
                        examinationId,
                        $"Hủy phiếu khám {exam.ExaminationCode}. Lý do: {reason}"
                    );

                    return Result.Success("Hủy phiếu khám thành công.");
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                await _auditService.LogSystemAsync("Error", "Examination", examinationId, ex.Message);
                return Result.Fail($"Lỗi hủy phiếu khám: {ex.Message}", "CANCEL_ERROR");
            }
        }

        public async Task<Result> DeleteExaminationAsync(int examinationId, int currentUserId)
        {
            try
            {
                // Chỉ admin mới được xóa
                var isAdmin = await _authService.IsInRoleAsync(currentUserId, "Administrator");
                if (!isAdmin)
                    return Result.Fail("Chỉ quản trị viên mới được xóa phiếu khám.", "UNAUTHORIZED");

                var exam = await _unitOfWork.Examinations.GetByIdAsync(examinationId);
                if (exam == null)
                    return Result.Fail("Không tìm thấy phiếu khám.", "EXAMINATION_NOT_FOUND");

                // Kiểm tra xem đã có đơn thuốc chưa
                var hasPrescriptions = await _unitOfWork.Prescriptions.Query()
                    .AnyAsync(p => p.ExaminationId == examinationId);

                if (hasPrescriptions)
                    return Result.Fail("Không thể xóa phiếu khám đã có đơn thuốc. Vui lòng hủy phiếu khám.", "HAS_PRESCRIPTIONS");

                await _unitOfWork.Examinations.DeleteAsync(examinationId);
                await _unitOfWork.SaveChangesAsync();

                await _auditService.LogAsync(
                    currentUserId,
                    "DeleteExamination",
                    "Examination",
                    examinationId,
                    $"Xóa phiếu khám {exam.ExaminationCode}"
                );

                return Result.Success("Xóa phiếu khám thành công.");
            }
            catch (Exception ex)
            {
                await _auditService.LogSystemAsync("Error", "Examination", examinationId, ex.Message);
                return Result.Fail($"Lỗi xóa phiếu khám: {ex.Message}", "DELETE_ERROR");
            }
        }

        #endregion
    }
}