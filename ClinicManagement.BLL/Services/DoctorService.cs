using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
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
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IAuthenticationService _authService;
        private readonly IDbContextFactory<ClinicDbContext> _contextFactory;

        public DoctorService(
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


        public async Task<Result<DoctorDetailDto>> CreateDoctorAsync(DoctorCreateDto dto, int currentUserId)
        {
            try
            {
                // Check permission
                var hasPermission = await CheckPermissionAsync(currentUserId, "CreateDoctor");
                if (!hasPermission)
                    return Result<DoctorDetailDto>.Fail("Không có quyền tạo bác sĩ", "UNAUTHORIZED");

                // Validate DTO
                var validationResult = ValidateDoctorDto(dto);
                if (!validationResult.IsSuccess)
                    return Result<DoctorDetailDto>.Fail(validationResult.Message, validationResult.ErrorCode);

                
                // Check duplicate doctor
                var doctorExists = await _unitOfWork.Doctors.ExistsAsync(dto.FullName, dto.Specialty);
                if (doctorExists)
                    return Result<DoctorDetailDto>.Fail("Bác sĩ đã tồn tại trong hệ thống", "DUPLICATE_DOCTOR");

                await _unitOfWork.BeginTransactionAsync();

                // Generate doctor code
                var doctorCode = await _unitOfWork.Doctors.GenerateNewDoctorCodeAsync();

                // Create entity
                var doctor = dto.ToEntity(currentUserId.ToString());
                doctor.DoctorCode = doctorCode;
                doctor.CreatedBy = currentUserId.ToString();

                // Save to database
                var createdDoctor = await _unitOfWork.Doctors.AddAsync(doctor);
                await _unitOfWork.SaveAsync();

                // Audit log
                await _auditService.LogAsync(currentUserId, "CreateDoctor", "Doctor", createdDoctor.DoctorId);

                await _unitOfWork.CommitTransactionAsync();

                // Return result
                var resultDto = createdDoctor.ToDoctorDetailDto();
                return Result<DoctorDetailDto>.Success(resultDto, "Tạo bác sĩ thành công");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<DoctorDetailDto>.Fail($"Lỗi khi tạo bác sĩ: {ex.Message}", "CREATE_ERROR");
            }
        }

        public async Task<Result<List<DoctorListDto>>> GetAllDoctorsAsync()
        {
            try
            {
                await using var context = _contextFactory.CreateDbContext();
                var doctors = await context.Doctors
                    .Where(d => d.IsActive)
                    .Select(d => new DoctorListDto
                    {
                        DoctorId = d.DoctorId,
                        FullName = d.FullName,
                        Specialty = d.Specialty,
                        // ... map các trường cần
                    })
                    .OrderBy(d => d.FullName)
                    .ToListAsync();

                return Result<List<DoctorListDto>>.Success(doctors);
            }
            catch (Exception ex)
            {
                return Result<List<DoctorListDto>>.Fail($"Lỗi tải bác sĩ: {ex.Message}");
            }
        }

        public async Task<Result<DoctorDetailDto>> UpdateDoctorAsync(DoctorUpdateDto dto, int currentUserId)
        {
            try
            {
                // Check permission
                var hasPermission = await CheckPermissionAsync(currentUserId, "UpdateDoctor");
                if (!hasPermission)
                    return Result<DoctorDetailDto>.Fail("Không có quyền cập nhật bác sĩ", "UNAUTHORIZED");

                // Validate DTO
                var validationResult = ValidateDoctorDto(dto);
                if (!validationResult.IsSuccess)
                    return Result<DoctorDetailDto>.Fail(validationResult.Message, validationResult.ErrorCode);

                // Get existing doctor
                var existingDoctor = await _unitOfWork.Doctors.GetByIdAsync(dto.DoctorId);
                if (existingDoctor == null)
                    return Result<DoctorDetailDto>.Fail("Không tìm thấy bác sĩ", "DOCTOR_NOT_FOUND");

                

                await _unitOfWork.BeginTransactionAsync();

                // Update entity
                dto.UpdateEntity(existingDoctor, currentUserId.ToString());
                existingDoctor.UpdatedBy = currentUserId.ToString();
                existingDoctor.UpdatedAt = DateTime.Now;

                // Save changes
                await _unitOfWork.Doctors.UpdateAsync(existingDoctor);
                await _unitOfWork.SaveAsync();

                // Audit log
                await _auditService.LogAsync(currentUserId, "UpdateDoctor", "Doctor", dto.DoctorId,
                    $"Cập nhật bác sĩ: {existingDoctor.FullName}");

                await _unitOfWork.CommitTransactionAsync();

                // Return result
                var updatedDoctor = await _unitOfWork.Doctors.GetDoctorWithFullHistoryAsync(dto.DoctorId);
                var resultDto = updatedDoctor?.ToDoctorDetailDto();
                return Result<DoctorDetailDto>.Success(resultDto!, "Cập nhật bác sĩ thành công");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<DoctorDetailDto>.Fail($"Lỗi khi cập nhật bác sĩ: {ex.Message}", "UPDATE_ERROR");
            }
        }

        public async Task<Result> DeleteDoctorAsync(int doctorId, int currentUserId)
        {
            try
            {
                // Check permission
                var hasPermission = await CheckPermissionAsync(currentUserId, "DeleteDoctor");
                if (!hasPermission)
                    return Result.Fail("Không có quyền xóa bác sĩ", "UNAUTHORIZED");

                // Get doctor
                var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId);
                if (doctor == null)
                    return Result.Fail("Không tìm thấy bác sĩ", "DOCTOR_NOT_FOUND");

                // Check if doctor has examinations
                var hasExaminations = await _unitOfWork.Examinations.ExistsAsync(e => e.DoctorId == doctorId);
                if (hasExaminations)
                    return Result.Fail("Không thể xóa bác sĩ đã có lịch sử khám bệnh", "HAS_EXAMINATIONS");

                await _unitOfWork.BeginTransactionAsync();

                // Soft delete
                doctor.IsActive = false;
                doctor.IsDeleted = true;
                doctor.DeletedAt = DateTime.Now;
                doctor.DeletedBy = currentUserId.ToString();

                await _unitOfWork.Doctors.UpdateAsync(doctor);
                await _unitOfWork.SaveAsync();

                // Audit log
                await _auditService.LogAsync(currentUserId, "DeleteDoctor", "Doctor", doctorId,
                    $"Xóa bác sĩ: {doctor.FullName}");

                await _unitOfWork.CommitTransactionAsync();

                return Result.Success("Xóa bác sĩ thành công");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result.Fail($"Lỗi khi xóa bác sĩ: {ex.Message}", "DELETE_ERROR");
            }
        }

        public async Task<Result> RestoreDoctorAsync(int doctorId, int currentUserId)
        {
            try
            {
                // Check permission
                var hasPermission = await CheckPermissionAsync(currentUserId, "RestoreDoctor");
                if (!hasPermission)
                    return Result.Fail("Không có quyền khôi phục bác sĩ", "UNAUTHORIZED");

                // Get doctor
                var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId);
                if (doctor == null)
                    return Result.Fail("Không tìm thấy bác sĩ", "DOCTOR_NOT_FOUND");

                await _unitOfWork.BeginTransactionAsync();

                // Restore
                doctor.IsActive = true;
                doctor.IsDeleted = false;
                doctor.DeletedAt = null;
                doctor.DeletedBy = null;
                doctor.UpdatedAt = DateTime.Now;
                doctor.UpdatedBy = currentUserId.ToString();

                await _unitOfWork.Doctors.UpdateAsync(doctor);
                await _unitOfWork.SaveAsync();

                // Audit log
                await _auditService.LogAsync(currentUserId, "RestoreDoctor", "Doctor", doctorId,
                    $"Khôi phục bác sĩ: {doctor.FullName}");

                await _unitOfWork.CommitTransactionAsync();

                return Result.Success("Khôi phục bác sĩ thành công");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result.Fail($"Lỗi khi khôi phục bác sĩ: {ex.Message}", "RESTORE_ERROR");
            }
        }

        public async Task<Result> ToggleDoctorStatusAsync(int doctorId, int currentUserId)
        {
            try
            {
                // Check permission
                var hasPermission = await CheckPermissionAsync(currentUserId, "UpdateDoctor");
                if (!hasPermission)
                    return Result.Fail("Không có quyền thay đổi trạng thái bác sĩ", "UNAUTHORIZED");

                // Get doctor
                var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId);
                if (doctor == null)
                    return Result.Fail("Không tìm thấy bác sĩ", "DOCTOR_NOT_FOUND");

                await _unitOfWork.BeginTransactionAsync();

                // Toggle status
                doctor.IsActive = !doctor.IsActive;
                doctor.UpdatedAt = DateTime.Now;
                doctor.UpdatedBy = currentUserId.ToString();

                await _unitOfWork.Doctors.UpdateAsync(doctor);
                await _unitOfWork.SaveAsync();

                // Audit log
                var action = doctor.IsActive ? "Kích hoạt" : "Vô hiệu hóa";
                await _auditService.LogAsync(currentUserId, "ToggleDoctorStatus", "Doctor", doctorId,
                    $"{action} bác sĩ: {doctor.FullName}");

                await _unitOfWork.CommitTransactionAsync();

                return Result.Success($"{(doctor.IsActive ? "Kích hoạt" : "Vô hiệu hóa")} bác sĩ thành công");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result.Fail($"Lỗi khi thay đổi trạng thái bác sĩ: {ex.Message}", "TOGGLE_STATUS_ERROR");
            }
        }

        #endregion

        #region Query Operations

        public async Task<Result<DoctorDetailDto>> GetDoctorByIdAsync(int doctorId)
        {
            try
            {
                // Get from database
                var doctor = await _unitOfWork.Doctors.GetDoctorWithFullHistoryAsync(doctorId);
                if (doctor == null)
                    return Result<DoctorDetailDto>.Fail("Không tìm thấy bác sĩ", "DOCTOR_NOT_FOUND");

                var dto = doctor.ToDoctorDetailDto();
                return Result<DoctorDetailDto>.Success(dto);
            }
            catch (Exception ex)
            {
                return Result<DoctorDetailDto>.Fail($"Lỗi khi lấy thông tin bác sĩ: {ex.Message}", "GET_ERROR");
            }
        }

        public async Task<Result<DoctorDetailDto>> GetDoctorByCodeAsync(string doctorCode)
        {
            try
            {
                var doctor = await _unitOfWork.Doctors.GetByCodeAsync(doctorCode);
                if (doctor == null)
                    return Result<DoctorDetailDto>.Fail("Không tìm thấy bác sĩ", "DOCTOR_NOT_FOUND");

                var dto = doctor.ToDoctorDetailDto();
                return Result<DoctorDetailDto>.Success(dto);
            }
            catch (Exception ex)
            {
                return Result<DoctorDetailDto>.Fail($"Lỗi khi lấy thông tin bác sĩ: {ex.Message}", "GET_ERROR");
            }
        }

        public async Task<PagedResult<IEnumerable<DoctorListDto>>> GetDoctorsPagedAsync(DoctorFilterDto filter)
        {
            try
            {
                filter = filter.NormalizeFilter();

                // Get from database
                var (doctors, totalCount) = await _unitOfWork.Doctors.GetPagedAsync(
                    pageIndex: filter.PageIndex,
                    pageSize: filter.PageSize,
                    searchKeyword: filter.SearchKeyword,
                    specialty: filter.Specialty,
                    minYearsOfExperience: filter.MinYearsOfExperience,
                    maxYearsOfExperience: filter.MaxYearsOfExperience,
                    isActive: filter.IsActive,
                    sortBy: filter.SortBy,
                    ascending: filter.SortAscending);

                var dtos = doctors.ToDoctorListDtos();
                var result = PagedResult<IEnumerable<DoctorListDto>>.Success(dtos, totalCount, filter.PageIndex, filter.PageSize);

                return result;
            }
            catch (Exception ex)
            {
                return (PagedResult<IEnumerable<DoctorListDto>>)PagedResult<IEnumerable<DoctorListDto>>.Fail($"Lỗi khi lấy danh sách bác sĩ: {ex.Message}", "GET_PAGED_ERROR");
            }
        }

        public async Task<Result<IEnumerable<DoctorListDto>>> SearchDoctorsAsync(string keyword, int limit = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return Result<IEnumerable<DoctorListDto>>.Success(new List<DoctorListDto>());

                var doctors = await _unitOfWork.Doctors.SearchAsync(keyword);
                var dtos = doctors.Take(limit).ToDoctorListDtos();

                return Result<IEnumerable<DoctorListDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<DoctorListDto>>.Fail($"Lỗi khi tìm kiếm bác sĩ: {ex.Message}", "SEARCH_ERROR");
            }
        }

        public async Task<Result<IEnumerable<DoctorListDto>>> GetActiveDoctorsAsync()
        {
            try
            {
                var doctors = await _unitOfWork.Doctors.GetActiveDoctorsAsync();
                var dtos = doctors.ToDoctorListDtos();

                return Result<IEnumerable<DoctorListDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<DoctorListDto>>.Fail($"Lỗi khi lấy danh sách bác sĩ đang hoạt động: {ex.Message}", "GET_ACTIVE_ERROR");
            }
        }

        public async Task<Result<IEnumerable<DoctorListDto>>> GetDoctorsBySpecialtyAsync(string specialty)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(specialty))
                    return Result<IEnumerable<DoctorListDto>>.Success(new List<DoctorListDto>());

                var doctors = await _unitOfWork.Doctors.GetDoctorsBySpecialtyAsync(specialty);
                var dtos = doctors.ToDoctorListDtos();

                return Result<IEnumerable<DoctorListDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<DoctorListDto>>.Fail($"Lỗi khi lấy danh sách bác sĩ theo chuyên khoa: {ex.Message}", "GET_BY_SPECIALTY_ERROR");
            }
        }

        #endregion

        #region Validation Operations

        public async Task<Result<bool>> CheckDoctorExistsAsync(string fullName, string specialty, string licenseNumber)
        {
            try
            {
                var exists = await _unitOfWork.Doctors.ExistsAsync(fullName, specialty);
                return Result<bool>.Success(exists);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail($"Lỗi khi kiểm tra bác sĩ: {ex.Message}", "CHECK_EXISTS_ERROR");
            }
        }


        public async Task<Result<bool>> CheckDoctorAvailabilityAsync(int doctorId, DateTime date, TimeSpan time)
        {
            try
            {
                var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId);
                if (doctor == null || !doctor.IsActive)
                    return Result<bool>.Success(false);

                // Check if doctor has examination at this time
                var hasExamination = await _unitOfWork.Examinations.ExistsAsync(e =>
                    e.DoctorId == doctorId &&
                    e.ExaminationDate.Date == date.Date );

                return Result<bool>.Success(!hasExamination);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail($"Lỗi khi kiểm tra lịch trình bác sĩ: {ex.Message}", "CHECK_AVAILABILITY_ERROR");
            }
        }

        #endregion

        #region Business Operations

        public async Task<Result<IEnumerable<ExaminationSimpleDto>>> GetDoctorExaminationsAsync(int doctorId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var doctor = await _unitOfWork.Doctors.GetWithExaminationsAsync(doctorId, fromDate, toDate);
                if (doctor == null)
                    return Result<IEnumerable<ExaminationSimpleDto>>.Fail("Không tìm thấy bác sĩ", "DOCTOR_NOT_FOUND");

                var examinations = doctor.Examinations
                    .OrderByDescending(e => e.ExaminationDate)
                    .Select(e => new ExaminationSimpleDto
                    {
                        ExaminationId = e.ExaminationId,
                        ExaminationDate = e.ExaminationDate,
                        PatientName = e.Patient?.FullName ?? "N/A",
                        Diagnosis = e.Diagnosis ?? "",
                        ExaminationFee = e.ExaminationFee,
                        Rating = (int?)e.Rating
                    });

                return Result<IEnumerable<ExaminationSimpleDto>>.Success(examinations);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<ExaminationSimpleDto>>.Fail($"Lỗi khi lấy lịch sử khám: {ex.Message}", "GET_EXAMINATIONS_ERROR");
            }
        }

        public async Task<PagedResult<IEnumerable<ExaminationSimpleDto>>> GetDoctorExaminationsPagedAsync(
    int doctorId,
    int pageIndex = 1,
    int pageSize = 20,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            try
            {
                var query = _unitOfWork.Examinations.Query()
                    .Include(e => e.Patient)
                    .Where(e => e.DoctorId == doctorId);

                // Sửa phần filter ngày
                if (fromDate != null && fromDate.HasValue)
                    query = query.Where(e => e.ExaminationDate >= fromDate.Value);

                if (toDate != null && toDate.HasValue)
                    query = query.Where(e => e.ExaminationDate <= toDate.Value);

                var totalCount = await query.CountAsync();
                var examinations = await query
                    .OrderByDescending(e => e.ExaminationDate)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .Select(e => new ExaminationSimpleDto
                    {
                        ExaminationId = e.ExaminationId,
                        ExaminationDate = e.ExaminationDate,
                        PatientName = e.Patient != null ? e.Patient.FullName : "N/A", // Kiểm tra null
                        Diagnosis = e.Diagnosis ?? "",
                        ExaminationFee = e.ExaminationFee,
                        Rating = (int?)e.Rating
                    })
                    .ToListAsync();

                return PagedResult<IEnumerable<ExaminationSimpleDto>>.Success(
                    examinations, totalCount, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                return (PagedResult<IEnumerable<ExaminationSimpleDto>>)PagedResult<IEnumerable<ExaminationSimpleDto>>.Fail(
                    $"Lỗi khi lấy lịch sử khám: {ex.Message}",
                    "GET_EXAMINATIONS_PAGED_ERROR");
            }
        }

        public async Task<Result<IEnumerable<DoctorListDto>>> GetDoctorsWithScheduleAsync(DateTime date)
        {
            try
            {
                var doctors = await _unitOfWork.Doctors.GetDoctorsWithExaminationsOnDateAsync(date);
                var dtos = doctors.ToDoctorListDtos();

                return Result<IEnumerable<DoctorListDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<DoctorListDto>>.Fail($"Lỗi khi lấy danh sách bác sĩ có lịch trình: {ex.Message}", "GET_WITH_SCHEDULE_ERROR");
            }
        }

        public async Task<Result> AssignUserAccountAsync(int doctorId, int userId, int currentUserId)
        {
            try
            {
                // Check permission
                var hasPermission = await CheckPermissionAsync(currentUserId, "AssignUserToDoctor");
                if (!hasPermission)
                    return Result.Fail("Không có quyền gán tài khoản", "UNAUTHORIZED");

                var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId);
                if (doctor == null)
                    return Result.Fail("Không tìm thấy bác sĩ", "DOCTOR_NOT_FOUND");

                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user == null)
                    return Result.Fail("Không tìm thấy người dùng", "USER_NOT_FOUND");

                // Check if user is already assigned to another doctor
                var existingAssignment = await _unitOfWork.Doctors.GetByUserIdAsync(userId);
                if (existingAssignment != null && existingAssignment.DoctorId != doctorId)
                    return Result.Fail("Người dùng đã được gán cho bác sĩ khác", "USER_ALREADY_ASSIGNED");

                await _unitOfWork.BeginTransactionAsync();

                doctor.UserAccount = user;
                doctor.UpdatedAt = DateTime.Now;
                doctor.UpdatedBy = currentUserId.ToString();

                await _unitOfWork.Doctors.UpdateAsync(doctor);
                await _unitOfWork.SaveAsync();

                // Audit log
                await _auditService.LogAsync(currentUserId, "AssignUserToDoctor", "Doctor", doctorId,
                    $"Gán tài khoản {user.Username} cho bác sĩ {doctor.FullName}");

                await _unitOfWork.CommitTransactionAsync();

                return Result.Success("Gán tài khoản thành công");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result.Fail($"Lỗi khi gán tài khoản: {ex.Message}", "ASSIGN_USER_ERROR");
            }
        }

        public async Task<Result<DoctorDetailDto>> GetDoctorByUserAsync(int userId)
        {
            try
            {
                var doctor = await _unitOfWork.Doctors.GetByUserIdAsync(userId);
                if (doctor == null)
                    return Result<DoctorDetailDto>.Fail("Không tìm thấy bác sĩ liên kết với tài khoản", "DOCTOR_NOT_FOUND");

                var dto = doctor.ToDoctorDetailDto();
                return Result<DoctorDetailDto>.Success(dto);
            }
            catch (Exception ex)
            {
                return Result<DoctorDetailDto>.Fail($"Lỗi khi lấy thông tin bác sĩ theo người dùng: {ex.Message}", "GET_BY_USER_ERROR");
            }
        }

        #endregion

        #region Statistics & Reports

        public async Task<Result<Dictionary<string, int>>> GetSpecialtyStatisticsAsync()
        {
            try
            {
                var stats = await _unitOfWork.Doctors.GetDoctorSpecialtyStatisticsAsync();
                return Result<Dictionary<string, int>>.Success(stats);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<string, int>>.Fail($"Lỗi khi lấy thống kê chuyên khoa: {ex.Message}", "GET_SPECIALTY_STATS_ERROR");
            }
        }

        public async Task<Result<IEnumerable<TopDoctorDto>>> GetTopBusyDoctorsAsync(DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            try
            {
                var busyDoctors = await _unitOfWork.Doctors.GetTopBusyDoctorsAsync(fromDate, toDate, topCount);

                var result = busyDoctors.Select(x => new TopDoctorDto
                {
                    DoctorId = x.Doctor.DoctorId,
                    DoctorCode = x.Doctor.DoctorCode,
                    FullName = x.Doctor.FullName,
                    Specialty = x.Doctor.Specialty,
                    ExaminationCount = x.ExaminationCount,
                    TotalRevenue = x.Doctor.Examinations
                        .Where(e => e.ExaminationDate >= fromDate && e.ExaminationDate <= toDate)
                        .Sum(e => e.ExaminationFee)
                }).OrderByDescending(x => x.ExaminationCount).ToList();

                return Result<IEnumerable<TopDoctorDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TopDoctorDto>>.Fail($"Lỗi khi lấy top bác sĩ bận rộn: {ex.Message}", "GET_TOP_BUSY_ERROR");
            }
        }

        public async Task<Result<IEnumerable<DoctorRevenueDto>>> GetDoctorRevenueStatsAsync(DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            try
            {
                var examinations = await _unitOfWork.Examinations.GetByDateRangeAsync(fromDate, toDate);

                var revenueStats = examinations
                    .GroupBy(e => e.Doctor)
                    .Select(g => new DoctorRevenueDto
                    {
                        DoctorId = g.Key.DoctorId,
                        DoctorCode = g.Key.DoctorCode,
                        FullName = g.Key.FullName,
                        Specialty = g.Key.Specialty,
                        ExaminationCount = g.Count(),
                        TotalRevenue = g.Sum(e => e.ExaminationFee),
                        AverageRevenuePerExamination = g.Average(e => e.ExaminationFee)
                    })
                    .OrderByDescending(x => x.TotalRevenue)
                    .Take(topCount)
                    .ToList();

                return Result<IEnumerable<DoctorRevenueDto>>.Success(revenueStats);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<DoctorRevenueDto>>.Fail($"Lỗi khi lấy thống kê doanh thu: {ex.Message}", "GET_REVENUE_STATS_ERROR");
            }
        }

        public async Task<Result<DoctorStatsDto>> GetDoctorStatisticsAsync()
        {
            try
            {
                var totalDoctors = await _unitOfWork.Doctors.GetTotalCountAsync();
                var activeDoctors = await _unitOfWork.Doctors.GetTotalCountAsync(true);
                var specialtyStats = await _unitOfWork.Doctors.GetDoctorSpecialtyStatisticsAsync();

                // Get total examinations and revenue
                var allExaminations = await _unitOfWork.Examinations.GetAllAsync();
                var totalExaminations = allExaminations.Count();
                var totalRevenue = allExaminations.Sum(e => e.ExaminationFee);

                // Calculate average experience
                var allDoctors = await _unitOfWork.Doctors.GetAllAsync();
                

                var stats = new DoctorStatsDto
                {
                    TotalDoctors = totalDoctors,
                    ActiveDoctors = activeDoctors,
                    InactiveDoctors = totalDoctors - activeDoctors,
                    TotalExaminations = totalExaminations,
                    TotalRevenue = totalRevenue,
                    SpecialtyDistribution = specialtyStats,
                };

                return Result<DoctorStatsDto>.Success(stats);
            }
            catch (Exception ex)
            {
                return Result<DoctorStatsDto>.Fail($"Lỗi khi lấy thống kê tổng quan: {ex.Message}", "GET_STATISTICS_ERROR");
            }
        }

        #endregion

        #region Import/Export (Simplified versions)

        public async Task<Result<IEnumerable<DoctorListDto>>> ImportDoctorsAsync(
    List<DoctorCreateDto> doctors, int currentUserId)
        {
            try
            {
                // Check permission
                var hasPermission = await CheckPermissionAsync(currentUserId, "ImportDoctors");
                if (!hasPermission)
                    return Result<IEnumerable<DoctorListDto>>.Fail(
                        "Không có quyền import bác sĩ", "UNAUTHORIZED");

                var importedDoctors = new List<Doctor>();
                var errors = new List<string>();
                var successCount = 0;

                await _unitOfWork.BeginTransactionAsync();

                foreach (var dto in doctors)
                {
                    try
                    {
                        // Validate and create each doctor
                        var validationResult = ValidateDoctorDto(dto);
                        if (!validationResult.IsSuccess)
                        {
                            errors.Add($"{dto.FullName}: {validationResult.Message}");
                            continue;
                        }

                        
                        // Create doctor
                        var doctorCode = await _unitOfWork.Doctors.GenerateNewDoctorCodeAsync();
                        var doctor = dto.ToEntity(currentUserId.ToString());
                        doctor.DoctorCode = doctorCode;
                        doctor.CreatedBy = currentUserId.ToString();

                        var createdDoctor = await _unitOfWork.Doctors.AddAsync(doctor);
                        importedDoctors.Add(createdDoctor);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"{dto.FullName}: {ex.Message}");
                    }
                }

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitTransactionAsync();

                // Audit log
                await _auditService.LogAsync(currentUserId, "ImportDoctors", "Doctor", 0,
                    $"Import {successCount} bác sĩ, {errors.Count} lỗi");

                var resultDtos = importedDoctors.ToDoctorListDtos();

                // Sử dụng Success với message thay vì PartialSuccess
                if (errors.Count > 0)
                {
                    return Result<IEnumerable<DoctorListDto>>.Success(
                        resultDtos,
                        $"Import thành công {successCount} bác sĩ, {errors.Count} lỗi: {string.Join("; ", errors.Take(5))}");
                }

                return Result<IEnumerable<DoctorListDto>>.Success(
                    resultDtos,
                    $"Import thành công {successCount} bác sĩ");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<IEnumerable<DoctorListDto>>.Fail(
                    $"Lỗi khi import bác sĩ: {ex.Message}",
                    "IMPORT_ERROR");
            }
        }

        public async Task<Result<byte[]>> ExportDoctorsToExcelAsync(DoctorFilterDto filter)
        {
            try
            {
                // Simple implementation - in real scenario, use EPPlus or similar library
                var (doctors, _) = await _unitOfWork.Doctors.GetPagedAsync(
                    pageIndex: 1,
                    pageSize: 10000, // Export all
                    searchKeyword: filter.SearchKeyword,
                    specialty: filter.Specialty,
                    minYearsOfExperience: filter.MinYearsOfExperience,
                    maxYearsOfExperience: filter.MaxYearsOfExperience,
                    isActive: filter.IsActive);

                // Create CSV content (simplified - use proper Excel library in production)
                var csvContent = new System.Text.StringBuilder();
                csvContent.AppendLine("Mã BS,Họ tên,Chuyên khoa,Số năm KN,Số ĐT,Email,Trạng thái");


                var bytes = System.Text.Encoding.UTF8.GetBytes(csvContent.ToString());
                return Result<byte[]>.Success(bytes, "Export thành công");
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Fail($"Lỗi khi export bác sĩ: {ex.Message}", "EXPORT_ERROR");
            }
        }

        #endregion

        #region Private Helper Methods

        private async Task<bool> CheckPermissionAsync(int userId, string permission)
        {
            try
            {
                var result = await _authService.HasPermissionAsync(userId, permission);
                return result.IsSuccess && result.Data;
            }
            catch
            {
                return false;
            }
        }

        private Result ValidateDoctorDto(DoctorCreateDto dto)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(dto);

            if (!Validator.TryValidateObject(dto, validationContext, validationResults, true))
            {
                var errorMessages = validationResults.Select(v => v.ErrorMessage ?? "Validation error");
                return Result.Fail(string.Join("; ", errorMessages), "VALIDATION_ERROR");
            }

            return Result.Success();
        }

        public async Task<PagedResult<IEnumerable<DoctorListDto>>> GetDoctorsPagedAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            string? searchKeyword = null,
            string? specialty = null,
            bool? isActive = null,
            string? orderBy = null,
            bool ascending = true)
        {
            try
            {
                var query = _unitOfWork.Doctors.Query();

                // Lọc theo từ khóa (họ tên, mã bác sĩ, số chứng chỉ)
                if (!string.IsNullOrWhiteSpace(searchKeyword))
                {
                    searchKeyword = searchKeyword.Trim().ToLower();
                    query = query.Where(d =>
                        d.FullName.ToLower().Contains(searchKeyword) ||
                        d.DoctorCode.ToLower().Contains(searchKeyword));
                }

                // Lọc theo chuyên khoa
                if (!string.IsNullOrWhiteSpace(specialty))
                {
                    specialty = specialty.Trim();
                    query = query.Where(d => d.Specialty == specialty);
                }

                // Lọc theo trạng thái hoạt động
                if (isActive.HasValue)
                {
                    query = query.Where(d => d.IsActive == isActive.Value);
                }

                // Đếm tổng số bản ghi trước khi phân trang
                var totalCount = await query.CountAsync();

                // Sắp xếp
                if (!string.IsNullOrWhiteSpace(orderBy))
                {
                    orderBy = orderBy.Trim();
                    bool isDesc = !ascending;

                    query = orderBy.ToLower() switch
                    {
                        "fullname" => isDesc ? query.OrderByDescending(d => d.FullName) : query.OrderBy(d => d.FullName),
                        "doctorcode" => isDesc ? query.OrderByDescending(d => d.DoctorCode) : query.OrderBy(d => d.DoctorCode),
                        "specialty" => isDesc ? query.OrderByDescending(d => d.Specialty) : query.OrderBy(d => d.Specialty),
                        "isactive" => isDesc ? query.OrderByDescending(d => d.IsActive) : query.OrderBy(d => d.IsActive),
                        _ => isDesc ? query.OrderByDescending(d => d.FullName) : query.OrderBy(d => d.FullName)
                    };
                }
                else
                {
                    query = query.OrderBy(d => d.FullName);
                }

                // Phân trang
                var doctors = await query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // Map sang DTO
                var doctorDtos = doctors.Select(d => d.ToDoctorListDto()).ToList();

                return PagedResult<IEnumerable<DoctorListDto>>.Success(
                    doctorDtos,
                    totalCount,
                    pageIndex,
                    pageSize);
            }
            catch (Exception ex)
            {
                await _auditService.LogSystemAsync(
                    "Error",
                    "Doctor",
                    null,
                    $"Lỗi lấy danh sách bác sĩ phân trang: {ex.Message}");

                return (PagedResult<IEnumerable<DoctorListDto>>)PagedResult<IEnumerable<DoctorListDto>>.Fail(
                    $"Lỗi hệ thống: {ex.Message}",
                    "QUERY_ERROR");
            }
        }

        public async Task<Result<IEnumerable<Doctor>>> GetAllAsync()
        {
            try
            {
                var doctors = await _unitOfWork.Doctors.GetAllAsync();
                return Result<IEnumerable<Doctor>>.Success(doctors, "Lấy danh sách bác sĩ thành công");
            }
            catch (Exception ex)
            {
                await _auditService.LogSystemAsync("Error", "Doctor", null, ex.Message);
                return Result<IEnumerable<Doctor>>.Fail($"Lỗi khi lấy danh sách bác sĩ: {ex.Message}");
            }
        }

        #endregion
    }
}