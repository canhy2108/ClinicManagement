using ClinicManagement.Entities;
using System.Linq.Expressions;

namespace ClinicManagement.Data.Interfaces
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<Patient?> GetByPatientCodeAsync(string patientCode);
        Task<Patient?> GetByPhoneAsync(string phone);
        Task<Patient?> GetByEmailAsync(string email);
        Task<Patient?> GetByIdentityNumberAsync(string identityNumber);
        Task<string> GenerateNewPatientCodeAsync();

        Task<(List<Patient> Data, int Total)> GetPatientsPagedAsync(
            int pageIndex,
            int pageSize,
            string? searchKeyword,
            string? gender,
            bool? isActive
        );
        IQueryable<Patient> GetQueryable();

        Task<IEnumerable<Patient>> AdvancedSearchAsync(
            string? keyword = null,
            string? gender = null,
            DateTime? fromBirthDate = null,
            DateTime? toBirthDate = null,
            string? bloodType = null,
            bool? hasAllergy = null);

        Task<(IEnumerable<Patient> Patients, int TotalCount)> GetPatientsPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            string? searchKeyword = null,
            string? gender = null,
            DateTime? fromBirthDate = null,
            DateTime? toBirthDate = null,
            string? bloodType = null,
            bool? hasAllergy = null,
            bool? isActive = null,
            Expression<Func<Patient, object>>? orderBy = null,
            bool ascending = true);

        Task<IEnumerable<Patient>> GetPatientsWithExaminationInRangeAsync(
            DateTime fromDate, DateTime toDate);

        Task<bool> IsPatientExistAsync(string fullName, DateTime dateOfBirth, string? phone = null);
        Task<Patient?> GetPatientWithFullHistoryAsync(int patientId);
        Task<Dictionary<string, int>> GetPatientGenderStatisticsAsync();
        Task<Dictionary<string, int>> GetNewPatientsByMonthAsync(int year);
        Task<IEnumerable<Patient>> SearchAsync(string keyword);
    }
}