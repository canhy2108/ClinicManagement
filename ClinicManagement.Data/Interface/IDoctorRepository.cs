using ClinicManagement.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ClinicManagement.Data.Interfaces
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
        // Basic CRUD operations
        Task<Doctor?> GetByIdAsync(int doctorId, bool includeDetails = false);
        Task<Doctor?> GetByCodeAsync(string doctorCode);
        Task<Doctor?> GetByPhoneAsync(string phone);
        Task<Doctor?> GetByEmailAsync(string email);
        Task<Doctor?> GetByUserIdAsync(int userId);

        // Search operations
        Task<IEnumerable<Doctor>> SearchAsync(string keyword);
        Task<IEnumerable<Doctor>> AdvancedSearchAsync(
            string? keyword = null,
            string? specialty = null,
            int? minYearsOfExperience = null,
            int? maxYearsOfExperience = null,
            bool? isActive = null);

        // Paged operations
        Task<(IEnumerable<Doctor> Items, int TotalCount)> GetPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            string? searchKeyword = null,
            string? specialty = null,
            int? minYearsOfExperience = null,
            int? maxYearsOfExperience = null,
            bool? isActive = null,
            string? sortBy = null,
            bool ascending = true);

        
        Task<bool> ExistsAsync(string fullName, string specialty);
        Task<string> GenerateNewDoctorCodeAsync();
        Task<IEnumerable<Doctor>> GetActiveDoctorsAsync();
        Task<IEnumerable<Doctor>> GetDoctorsWithExaminationsOnDateAsync(DateTime date);

        // Statistics
        Task<Dictionary<string, int>> GetDoctorSpecialtyStatisticsAsync();
        Task<IEnumerable<(Doctor Doctor, int ExaminationCount)>> GetTopBusyDoctorsAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10);

        // With includes
        Task<Doctor?> GetDoctorWithFullHistoryAsync(int doctorId);
        Task<Doctor?> GetWithExaminationsAsync(int doctorId, DateTime? fromDate = null, DateTime? toDate = null);

        // Audit operations
        Task<IEnumerable<Doctor>> GetRecentlyModifiedAsync(int count = 10);
        Task<int> GetTotalCountAsync(bool? isActive = null);

        // Custom queries
        Task<IEnumerable<Doctor>> GetDoctorsBySpecialtyAsync(string specialty);
        Task<IEnumerable<Doctor>> GetAvailableDoctorsAsync(DateTime date, TimeSpan time);
    }
}