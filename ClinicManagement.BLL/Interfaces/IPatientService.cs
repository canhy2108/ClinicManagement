using System.Linq.Expressions;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.Interfaces
{
    public interface IPatientService
    {
        #region CRUD Operations
        Task<Result<PatientDetailDto>> CreatePatientAsync(PatientCreateDto dto, int currentUserId);
        Task<Result<PatientDetailDto>> UpdatePatientAsync(int patientId, PatientUpdateDto dto, int currentUserId);
        Task<Result> DeletePatientAsync(int patientId, int currentUserId);
        Task<Result> RestorePatientAsync(int patientId, int currentUserId);
        #endregion

        #region Query Operations
        Task<Result<(List<PatientListDto> Data, int Total)>> GetPatientsPagedAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            string? searchKeyword = null,
            string? gender = null,
            //DateTime? fromBirthDate = null,
            //DateTime? toBirthDate = null,
            //string? bloodType = null,
            //bool? hasAllergy = null,
            bool? isActive = null);
        //string? orderBy = null,
        //bool ascending = true

        Task<Result<PatientDetailDto>> GetPatientByIdAsync(int patientId);
        Task<Result<PatientDetailDto>> GetPatientByCodeAsync(string patientCode);
        Task<Result<PatientDetailDto>> GetPatientByPhoneAsync(string phone);
        Task<Result<IEnumerable<PatientListDto>>> SearchPatientsAsync(string keyword, int limit = 10);
        #endregion

        #region Business Operations
        Task<Result<bool>> CheckPatientExistsAsync(string fullName, DateTime dateOfBirth, string? phone = null);
        Task<Result<PatientDetailDto>> UpdateMedicalInfoAsync(int patientId, string allergyInfo, string medicalHistory, int currentUserId);
        #endregion

        #region Statistics
        Task<Result<Dictionary<string, int>>> GetPatientGenderStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task<Result<Dictionary<string, int>>> GetNewPatientsByMonthAsync(int year);
        Task<Result<Dictionary<DateTime, int>>> GetPatientsWithExaminationStatsAsync(DateTime fromDate, DateTime toDate);
        Task<Result<IEnumerable<Patient>>> GetAllAsync();
        #endregion
    }
}