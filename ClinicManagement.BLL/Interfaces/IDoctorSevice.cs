using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.Interfaces
{
    public interface IDoctorService
    {
        #region CRUD Operations
        Task<Result<DoctorDetailDto>> CreateDoctorAsync(DoctorCreateDto dto, int currentUserId);
        Task<Result<DoctorDetailDto>> UpdateDoctorAsync(DoctorUpdateDto dto, int currentUserId);
        Task<Result> DeleteDoctorAsync(int doctorId, int currentUserId);
        Task<Result> RestoreDoctorAsync(int doctorId, int currentUserId);
        Task<Result> ToggleDoctorStatusAsync(int doctorId, int currentUserId);
        #endregion

        #region Query Operations
        Task<Result<DoctorDetailDto>> GetDoctorByIdAsync(int doctorId);
        Task<Result<DoctorDetailDto>> GetDoctorByCodeAsync(string doctorCode);
        Task<PagedResult<IEnumerable<DoctorListDto>>> GetDoctorsPagedAsync(DoctorFilterDto filter);
        Task<Result<IEnumerable<DoctorListDto>>> SearchDoctorsAsync(string keyword, int limit = 10);
        Task<Result<IEnumerable<DoctorListDto>>> GetActiveDoctorsAsync();
        Task<Result<IEnumerable<DoctorListDto>>> GetDoctorsBySpecialtyAsync(string specialty);
        #endregion

        #region Validation Operations
        Task<Result<bool>> CheckDoctorExistsAsync(string fullName, string specialty, string licenseNumber);
        Task<Result<bool>> CheckDoctorAvailabilityAsync(int doctorId, DateTime date, TimeSpan time);
        #endregion

        #region Business Operations
        Task<Result<IEnumerable<ExaminationSimpleDto>>> GetDoctorExaminationsAsync(int doctorId, DateTime? fromDate = null, DateTime? toDate = null);
        Task<PagedResult<IEnumerable<ExaminationSimpleDto>>> GetDoctorExaminationsPagedAsync(int doctorId, int pageIndex = 1, int pageSize = 20, DateTime? fromDate = null, DateTime? toDate = null);
        Task<Result<IEnumerable<DoctorListDto>>> GetDoctorsWithScheduleAsync(DateTime date);
        Task<Result> AssignUserAccountAsync(int doctorId, int userId, int currentUserId);
        Task<Result<DoctorDetailDto>> GetDoctorByUserAsync(int userId);
        #endregion

        #region Statistics & Reports
        Task<Result<Dictionary<string, int>>> GetSpecialtyStatisticsAsync();
        Task<Result<List<DoctorListDto>>> GetAllDoctorsAsync();
        Task<Result<IEnumerable<TopDoctorDto>>> GetTopBusyDoctorsAsync(DateTime fromDate, DateTime toDate, int topCount = 10);
        Task<Result<IEnumerable<DoctorRevenueDto>>> GetDoctorRevenueStatsAsync(DateTime fromDate, DateTime toDate, int topCount = 10);
        Task<Result<DoctorStatsDto>> GetDoctorStatisticsAsync();
        #endregion

        #region Import/Export
        Task<Result<IEnumerable<DoctorListDto>>> ImportDoctorsAsync(List<DoctorCreateDto> doctors, int currentUserId);
        Task<Result<byte[]>> ExportDoctorsToExcelAsync(DoctorFilterDto filter);
        Task<PagedResult<IEnumerable<DoctorListDto>>> GetDoctorsPagedAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            string? searchKeyword = null,
            string? specialty = null,
            bool? isActive = null,
            string? orderBy = null,
            bool ascending = true);
        Task<Result<IEnumerable<Doctor>>> GetAllAsync();
        #endregion
    }

    // Supporting DTOs for statistics
    public class TopDoctorDto
    {
        public int DoctorId { get; set; }
        public string DoctorCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public int ExaminationCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class DoctorRevenueDto
    {
        public int DoctorId { get; set; }
        public string DoctorCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public decimal TotalRevenue { get; set; }
        public int ExaminationCount { get; set; }
        public decimal AverageRevenuePerExamination { get; set; }
    }

    public class DoctorStatsDto
    {
        public int TotalDoctors { get; set; }
        public int ActiveDoctors { get; set; }
        public int InactiveDoctors { get; set; }
        public int TotalExaminations { get; set; }
        public decimal TotalRevenue { get; set; }
        public int AverageExperienceYears { get; set; }
        public Dictionary<string, int> SpecialtyDistribution { get; set; } = new();
        public Dictionary<string, int> ExperienceDistribution { get; set; } = new();
    }
}