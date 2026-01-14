using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.UnitOfWork;
using ClinicManagement.Data;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace ClinicManagement.Business.Services
{
    public class PatientService : IPatientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDbContextFactory<ClinicDbContext> _contextFactory;
        private readonly IAuditService _auditService;
        private readonly IAuthenticationService _authService;

        public PatientService(
            IUnitOfWork unitOfWork,
            IAuditService auditService,
            IAuthenticationService authService,
            IDbContextFactory<ClinicDbContext> contextFactory)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _authService = authService;
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        #region CRUD Operations
        public async Task<Result<PatientDetailDto>> CreatePatientAsync(PatientCreateDto dto, int currentUserId)
        {
            try
            {
                // Kiểm tra quyền
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "ManagePatients");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result<PatientDetailDto>.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                // Validation DTO
                var validationContext = new ValidationContext(dto);
                var validationResults = new List<ValidationResult>();
                if (!Validator.TryValidateObject(dto, validationContext, validationResults, true))
                {
                    var errors = validationResults.Select(v => v.ErrorMessage!).ToList();
                    return Result<PatientDetailDto>.Fail(errors, "VALIDATION_ERROR");
                }

                // Kiểm tra trùng
                var exists = await _unitOfWork.Patients.IsPatientExistAsync(
                    dto.FullName, dto.DateOfBirth, dto.Phone);
                if (exists)
                    return Result<PatientDetailDto>.Fail("Bệnh nhân đã tồn tại", "DUPLICATE_PATIENT");

                await _unitOfWork.BeginTransactionAsync();

                // Chuyển đổi từ DTO sang Entity
                var patient = dto.ToEntity();
                patient.PatientCode = await _unitOfWork.Patients.GenerateNewPatientCodeAsync();
                patient.CreatedAt = DateTime.Now;

                // Thêm vào database
                var createdPatient = await _unitOfWork.Patients.AddAsync(patient);
                await _unitOfWork.SaveChangesAsync();

                // Audit log
                await _auditService.LogAsync(currentUserId, "CreatePatient", "Patient",
                    createdPatient.PatientId,
                    $"Tạo bệnh nhân: {patient.FullName} ({patient.PatientCode})");

                await _unitOfWork.CommitTransactionAsync();

                // Trả về DTO
                var resultDto = createdPatient.ToPatientDetailDto();
                return Result<PatientDetailDto>.Success(resultDto, Constants.Messages.SaveSuccess);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<PatientDetailDto>.Fail($"Lỗi tạo bệnh nhân: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<PatientDetailDto>> UpdatePatientAsync(int patientId, PatientUpdateDto dto, int currentUserId)
        {
            try
            {
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "ManagePatients");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result<PatientDetailDto>.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                // Kiểm tra tồn tại
                var existingPatient = await _unitOfWork.Patients.GetByIdAsync(patientId);
                if (existingPatient == null)
                    return Result<PatientDetailDto>.Fail(Constants.Messages.DataNotFound, "PATIENT_NOT_FOUND");

                // Validation
                var validationContext = new ValidationContext(dto);
                var validationResults = new List<ValidationResult>();
                if (!Validator.TryValidateObject(dto, validationContext, validationResults, true))
                {
                    return Result<PatientDetailDto>.Fail(
                        validationResults.Select(v => v.ErrorMessage!).ToList(),
                        "VALIDATION_ERROR");
                }

                // Kiểm tra trùng (trừ chính bản thân)
                var exists = await _unitOfWork.Patients.IsPatientExistAsync(
                    dto.FullName, dto.DateOfBirth, dto.Phone);
                if (exists && !(dto.FullName == existingPatient.FullName &&
                               dto.DateOfBirth == existingPatient.DateOfBirth &&
                               dto.Phone == existingPatient.Phone))
                {
                    return Result<PatientDetailDto>.Fail("Bệnh nhân đã tồn tại", "DUPLICATE_PATIENT");
                }

                // Cập nhật thông tin
                existingPatient.FullName = dto.FullName.Trim();
                existingPatient.DateOfBirth = dto.DateOfBirth;
                existingPatient.Gender = dto.Gender.Trim();
                existingPatient.Address = dto.Address?.Trim() ?? string.Empty;
                existingPatient.Phone = dto.Phone?.Trim() ?? string.Empty;
                existingPatient.Email = dto.Email?.Trim() ?? string.Empty;
                existingPatient.BloodType = dto.BloodType?.Trim() ?? string.Empty;
                existingPatient.AllergyInfo = dto.AllergyInfo?.Trim() ?? string.Empty;
                existingPatient.MedicalHistory = dto.MedicalHistory?.Trim() ?? string.Empty;
                existingPatient.UpdatedAt = DateTime.Now;

                await _unitOfWork.Patients.UpdateAsync(existingPatient);
                await _unitOfWork.SaveChangesAsync();

                // Audit log
                await _auditService.LogAsync(currentUserId, "UpdatePatient", "Patient",
                    patientId,
                    $"Cập nhật bệnh nhân: {existingPatient.FullName}");

                // Load full để trả về
                var updatedPatient = await _unitOfWork.Patients.GetPatientWithFullHistoryAsync(patientId);
                return Result<PatientDetailDto>.Success(
                    updatedPatient!.ToPatientDetailDto(),
                    Constants.Messages.SaveSuccess);
            }
            catch (Exception ex)
            {
                return Result<PatientDetailDto>.Fail($"Lỗi cập nhật: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result> DeletePatientAsync(int patientId, int currentUserId)
        {
            try
            {
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "ManagePatients");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                var patient = await _unitOfWork.Patients.GetByIdAsync(patientId);
                if (patient == null)
                    return Result.Fail(Constants.Messages.DataNotFound, "PATIENT_NOT_FOUND");

                // Kiểm tra có lịch sử khám không
                var hasExaminations = await _unitOfWork.Examinations.GetByPatientIdAsync(patientId);
                if (hasExaminations.Any())
                    return Result.Fail("Không thể xóa bệnh nhân đã có lịch sử khám", "HAS_EXAMINATIONS");

                // Soft delete
                patient.IsActive = false;
                patient.UpdatedAt = DateTime.Now;
                await _unitOfWork.Patients.UpdateAsync(patient);
                await _unitOfWork.SaveChangesAsync();

                await _auditService.LogAsync(currentUserId, "DeletePatient", "Patient",
                    patientId,
                    $"Xóa bệnh nhân: {patient.FullName}");

                return Result.Success(Constants.Messages.DeleteSuccess);
            }
            catch (Exception ex)
            {
                return Result.Fail($"Lỗi xóa: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result> RestorePatientAsync(int patientId, int currentUserId)
        {
            try
            {
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "ManagePatients");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                var patient = await _unitOfWork.Patients.GetByIdAsync(patientId);
                if (patient == null)
                    return Result.Fail(Constants.Messages.DataNotFound, "PATIENT_NOT_FOUND");

                patient.IsActive = true;
                patient.UpdatedAt = DateTime.Now;
                await _unitOfWork.Patients.UpdateAsync(patient);
                await _unitOfWork.SaveChangesAsync();

                await _auditService.LogAsync(currentUserId, "RestorePatient", "Patient",
                    patientId,
                    $"Khôi phục bệnh nhân: {patient.FullName}");

                return Result.Success("Khôi phục thành công");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Lỗi khôi phục: {ex.Message}", "SYSTEM_ERROR");
            }
        }
        #endregion

        #region Query Operations

        //public static PagedResult<T> Fail(string errorMessage, string errorCode = "ERROR")
        //{
        //    return new PagedResult<T>
        //    {
        //        IsSuccess = false,
        //        //ErrorMessage = errorMessage,
        //        ErrorCode = errorCode,
        //        Data = default,
        //        TotalCount = 0,
        //        PageIndex = 1,
        //        PageSize = 10,
        //        Message = errorMessage
        //    };
        //}

        public async Task<Result<(List<PatientListDto> Data, int Total)>> GetPatientsPagedAsync(
                int pageIndex = 1,
                int pageSize = 50,
                string? searchKeyword = null,
                string? gender = null,
                bool? isActive = null)
        {
            try
            {
                // Tạo context mới mỗi lần gọi - KHÔNG disposed giữa chừng
                await using var context = _contextFactory.CreateDbContext();

                var query = context.Patients
                    .AsNoTracking()  // Không track entity → tiết kiệm memory
                    .AsQueryable();

                // Filter
                if (!string.IsNullOrWhiteSpace(searchKeyword))
                {
                    searchKeyword = searchKeyword.Trim().ToLower();
                    query = query.Where(p =>
                        p.FullName.ToLower().Contains(searchKeyword) ||
                        p.PatientCode.ToLower().Contains(searchKeyword) ||
                        p.Phone.Contains(searchKeyword));
                }

                if (!string.IsNullOrEmpty(gender) && gender != "Tất cả")
                {
                    query = query.Where(p => p.Gender == gender);
                }

                if (isActive.HasValue)
                {
                    query = query.Where(p => p.IsActive == isActive.Value);
                }

                // Đếm tổng trước khi phân trang
                int total = await query.CountAsync();

                // Lấy dữ liệu phân trang + map sang DTO
                var data = await query
                    .OrderByDescending(p => p.CreatedAt)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new PatientListDto
                    {
                        PatientId = p.PatientId,
                        PatientCode = p.PatientCode,
                        FullName = p.FullName,
                        Phone = p.Phone,
                        DateOfBirth = p.DateOfBirth,
                        Gender = p.Gender ?? "",
                        ExaminationCount = p.Examinations != null ? p.Examinations.Count : 0,
                        LastVisit = p.Examinations != null && p.Examinations.Any()
                            ? p.Examinations.OrderByDescending(e => e.ExaminationDate).First().ExaminationDate
                            : (DateTime?)null,
                        IsActive = p.IsActive
                        // Thêm các trường khác nếu cần
                    })
                    .ToListAsync();

                return Result<(List<PatientListDto> Data, int Total)>.Success((data, total));
            }
            catch (Exception ex)
            {
                // Log lỗi để debug
                Console.WriteLine($"Lỗi tải danh sách bệnh nhân: {ex.Message}\n{ex.StackTrace}");
                return Result<(List<PatientListDto> Data, int Total)>.Fail(
                    $"Lỗi tải danh sách: {ex.Message}", "DATABASE_ERROR");
            }
        }

        public async Task<Result<PatientDetailDto>> GetPatientByIdAsync(int patientId)
        {
            try
            {
                var patient = await _unitOfWork.Patients.GetPatientWithFullHistoryAsync(patientId);
                if (patient == null)
                    return Result<PatientDetailDto>.Fail(Constants.Messages.DataNotFound, "PATIENT_NOT_FOUND");

                return Result<PatientDetailDto>.Success(patient.ToPatientDetailDto());
            }
            catch (Exception ex)
            {
                return Result<PatientDetailDto>.Fail($"Lỗi truy vấn: {ex.Message}", "QUERY_ERROR");
            }
        }

        public async Task<Result<PatientDetailDto>> GetPatientByCodeAsync(string patientCode)
        {
            try
            {
                var patient = await _unitOfWork.Patients.GetByPatientCodeAsync(patientCode);
                if (patient == null)
                    return Result<PatientDetailDto>.Fail(Constants.Messages.DataNotFound, "PATIENT_NOT_FOUND");

                var fullPatient = await _unitOfWork.Patients.GetPatientWithFullHistoryAsync(patient.PatientId);
                return Result<PatientDetailDto>.Success(fullPatient!.ToPatientDetailDto());
            }
            catch (Exception ex)
            {
                return Result<PatientDetailDto>.Fail($"Lỗi truy vấn: {ex.Message}", "QUERY_ERROR");
            }
        }

        public async Task<Result<PatientDetailDto>> GetPatientByPhoneAsync(string phone)
        {
            try
            {
                var patient = await _unitOfWork.Patients.GetByPhoneAsync(phone);
                if (patient == null)
                    return Result<PatientDetailDto>.Fail("Không tìm thấy bệnh nhân", "PATIENT_NOT_FOUND");

                var fullPatient = await _unitOfWork.Patients.GetPatientWithFullHistoryAsync(patient.PatientId);
                return Result<PatientDetailDto>.Success(fullPatient!.ToPatientDetailDto());
            }
            catch (Exception ex)
            {
                return Result<PatientDetailDto>.Fail($"Lỗi truy vấn: {ex.Message}", "QUERY_ERROR");
            }
        }

        public async Task<Result<IEnumerable<PatientListDto>>> SearchPatientsAsync(string keyword, int limit = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return Result<IEnumerable<PatientListDto>>.Success(new List<PatientListDto>());

                var patients = await _unitOfWork.Patients.SearchAsync(keyword);
                var limitedPatients = patients.Take(limit);
                return Result<IEnumerable<PatientListDto>>.Success(limitedPatients.ToPatientListDtos());
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<PatientListDto>>.Fail($"Lỗi tìm kiếm: {ex.Message}", "SEARCH_ERROR");
            }
        }
        #endregion

        #region Business Operations
        public async Task<Result<bool>> CheckPatientExistsAsync(string fullName, DateTime dateOfBirth, string? phone = null)
        {
            try
            {
                var exists = await _unitOfWork.Patients.IsPatientExistAsync(fullName, dateOfBirth, phone);
                return Result<bool>.Success(exists);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail($"Lỗi kiểm tra: {ex.Message}", "CHECK_ERROR");
            }
        }

        public async Task<Result<PatientDetailDto>> UpdateMedicalInfoAsync(
            int patientId, string allergyInfo, string medicalHistory, int currentUserId)
        {
            try
            {
                var patient = await _unitOfWork.Patients.GetByIdAsync(patientId);
                if (patient == null)
                    return Result<PatientDetailDto>.Fail(Constants.Messages.DataNotFound, "PATIENT_NOT_FOUND");

                patient.AllergyInfo = allergyInfo?.Trim() ?? string.Empty;
                patient.MedicalHistory = medicalHistory?.Trim() ?? string.Empty;
                patient.UpdatedAt = DateTime.Now;

                await _unitOfWork.Patients.UpdateAsync(patient);
                await _unitOfWork.SaveChangesAsync();

                await _auditService.LogAsync(currentUserId, "UpdateMedicalInfo", "Patient",
                    patientId,
                    $"Cập nhật thông tin y tế: {patient.FullName}");

                var updatedPatient = await _unitOfWork.Patients.GetPatientWithFullHistoryAsync(patientId);
                return Result<PatientDetailDto>.Success(
                    updatedPatient!.ToPatientDetailDto(),
                    "Cập nhật thông tin y tế thành công");
            }
            catch (Exception ex)
            {
                return Result<PatientDetailDto>.Fail($"Lỗi cập nhật: {ex.Message}", "UPDATE_ERROR");
            }
        }
        #endregion

        #region Statistics
        public async Task<Result<Dictionary<string, int>>> GetPatientGenderStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var stats = await _unitOfWork.Patients.GetPatientGenderStatisticsAsync();
                return Result<Dictionary<string, int>>.Success(stats);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<string, int>>.Fail($"Lỗi thống kê: {ex.Message}", "STATS_ERROR");
            }
        }

        public async Task<Result<Dictionary<string, int>>> GetNewPatientsByMonthAsync(int year)
        {
            try
            {
                var stats = await _unitOfWork.Patients.GetNewPatientsByMonthAsync(year);
                return Result<Dictionary<string, int>>.Success(stats);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<string, int>>.Fail($"Lỗi thống kê: {ex.Message}", "STATS_ERROR");
            }
        }

        public async Task<Result<Dictionary<DateTime, int>>> GetPatientsWithExaminationStatsAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var patients = await _unitOfWork.Patients.GetPatientsWithExaminationInRangeAsync(fromDate, toDate);
                var stats = patients.GroupBy(p => p.CreatedAt.Date)
                                   .OrderBy(g => g.Key)
                                   .ToDictionary(g => g.Key, g => g.Count());
                return Result<Dictionary<DateTime, int>>.Success(stats);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<DateTime, int>>.Fail($"Lỗi thống kê: {ex.Message}", "STATS_ERROR");
            }
        }

        public async Task<Result<IEnumerable<Patient>>> GetAllAsync()
        {
            try
            {
                var patients = await _unitOfWork.Patients.GetAllAsync();
                return Result<IEnumerable<Patient>>.Success(patients, "Lấy danh sách bệnh nhân thành công");
            }
            catch (Exception ex)
            {
                await _auditService.LogSystemAsync("Error", "Patient", null, ex.Message);
                return Result<IEnumerable<Patient>>.Fail($"Lỗi khi lấy danh sách bệnh nhân: {ex.Message}");
            }
        }
        #endregion
    }
}