using ClinicManagement.Entities;
using ClinicManagement.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagement.Data.Repositories
{
    public class ExaminationRepository : Repository<Examination>, IExaminationRepository
    {
        public ExaminationRepository(ClinicDbContext context) : base(context)
        {
        }

        public async Task<Examination?> GetByExaminationCodeAsync(string examinationCode)
        {
            return await FirstOrDefaultAsync(
                e => e.ExaminationCode == examinationCode.Trim().ToUpper(),
                e => e.Patient,
                e => e.Doctor,
                e => e.Prescriptions!);
        }

        public async Task<string> GenerateNewExaminationCodeAsync()
        {
            var lastExam = await Query()
                .OrderByDescending(e => e.ExaminationCode)
                .FirstOrDefaultAsync();

            if (lastExam == null || string.IsNullOrEmpty(lastExam.ExaminationCode))
                return "PK00001";

            var lastCode = lastExam.ExaminationCode;
            if (lastCode.StartsWith("PK"))
            {
                if (int.TryParse(lastCode.Substring(2), out int number))
                {
                    return $"PK{(number + 1):00000}";
                }
            }

            return "PK00001";
        }

        public async Task<Examination?> GetExaminationFullDetailsAsync(int examinationId)
        {
            return await FirstOrDefaultAsync(
                e => e.ExaminationId == examinationId,
                e => e.Patient,
                e => e.Doctor,
                e => e.CreatedBy,
                e => e.Prescriptions!,
                e => e.Prescriptions!.Select(p => p.Medicine));
        }

        public async Task<IEnumerable<Examination>> GetByPatientIdAsync(int patientId, bool includeDetails = true)
        {
            var query = Query().Where(e => e.PatientId == patientId);

            if (includeDetails)
            {
                query = query.Include(e => e.Doctor)
                             .Include(e => e.Prescriptions!)
                             .ThenInclude(p => p.Medicine);
            }

            return await query.OrderByDescending(e => e.ExaminationDate).ToListAsync();
        }

        public async Task<IEnumerable<Examination>> GetByDoctorIdAsync(int doctorId, bool includeDetails = true)
        {
            var query = Query().Where(e => e.DoctorId == doctorId);

            if (includeDetails)
            {
                query = query.Include(e => e.Patient)
                             .Include(e => e.Prescriptions!)
                             .ThenInclude(p => p.Medicine);
            }

            return await query.OrderByDescending(e => e.ExaminationDate).ToListAsync();
        }

        public async Task<IEnumerable<Examination>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate, bool includeDetails = false)
        {
            var query = Query()
                .Where(e => e.ExaminationDate.Date >= fromDate.Date && e.ExaminationDate.Date <= toDate.Date);

            if (includeDetails)
            {
                query = query.Include(e => e.Patient)
                             .Include(e => e.Doctor);
            }

            return await query.OrderBy(e => e.ExaminationDate).ToListAsync();
        }

        public async Task<int> GetExaminationCountByDateAsync(DateTime date)
        {
            return await Query()
                .CountAsync(e => e.ExaminationDate.Date == date.Date);
        }

        public async Task<Dictionary<DateTime, int>> GetExaminationCountByPeriodAsync(DateTime fromDate, DateTime toDate, string groupBy = "day")
        {
            var query = Query()
                .Where(e => e.ExaminationDate.Date >= fromDate.Date && e.ExaminationDate.Date <= toDate.Date);

            return groupBy.ToLower() switch
            {
                "day" => await query.GroupBy(e => e.ExaminationDate.Date)
                                   .Select(g => new { Date = g.Key, Count = g.Count() })
                                   .OrderBy(x => x.Date)
                                   .ToDictionaryAsync(k => k.Date, v => v.Count),

                "month" => await query.GroupBy(e => new { e.ExaminationDate.Year, e.ExaminationDate.Month })
                                     .Select(g => new { Date = new DateTime(g.Key.Year, g.Key.Month, 1), Count = g.Count() })
                                     .OrderBy(x => x.Date)
                                     .ToDictionaryAsync(k => k.Date, v => v.Count),

                "year" => await query.GroupBy(e => e.ExaminationDate.Year)
                                    .Select(g => new { Date = new DateTime(g.Key, 1, 1), Count = g.Count() })
                                    .OrderBy(x => x.Date)
                                    .ToDictionaryAsync(k => k.Date, v => v.Count),

                _ => await query.GroupBy(e => e.ExaminationDate.Date)
                               .Select(g => new { Date = g.Key, Count = g.Count() })
                               .ToDictionaryAsync(k => k.Date, v => v.Count)
            };
        }

        public async Task<IEnumerable<Examination>> AdvancedSearchAsync(
            string? patientKeyword = null,
            string? doctorKeyword = null,
            string? symptoms = null,
            string? diagnosis = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            decimal? minFee = null,
            decimal? maxFee = null)
        {
            var query = QueryWithIncludes(e => e.Patient, e => e.Doctor);

            if (!string.IsNullOrWhiteSpace(patientKeyword))
                query = query.Where(e => e.Patient.FullName.Contains(patientKeyword) || e.Patient.PatientCode.Contains(patientKeyword));

            if (!string.IsNullOrWhiteSpace(doctorKeyword))
                query = query.Where(e => e.Doctor.FullName.Contains(doctorKeyword));

            if (!string.IsNullOrWhiteSpace(symptoms))
                query = query.Where(e => e.Symptoms.ToLower().Contains(symptoms.Trim().ToLower()));

            if (!string.IsNullOrWhiteSpace(diagnosis))
                query = query.Where(e => e.Diagnosis.ToLower().Contains(diagnosis.Trim().ToLower()));

            if (fromDate.HasValue)
                query = query.Where(e => e.ExaminationDate.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(e => e.ExaminationDate.Date <= toDate.Value.Date);

            if (minFee.HasValue)
                query = query.Where(e => e.ExaminationFee >= minFee.Value);

            if (maxFee.HasValue)
                query = query.Where(e => e.ExaminationFee <= maxFee.Value);

            return await query.OrderByDescending(e => e.ExaminationDate).ToListAsync();
        }

        public async Task<(IEnumerable<Examination> Examinations, int TotalCount)> GetExaminationsPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            string? patientKeyword = null,
            string? doctorKeyword = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            Expression<Func<Examination, object>>? orderBy = null,
            bool ascending = true,
            bool includeDetails = false)
        {
            var query = includeDetails
                ? QueryWithIncludes(e => e.Patient, e => e.Doctor)
                : Query();

            // Áp dụng filter
            if (!string.IsNullOrWhiteSpace(patientKeyword))
                query = query.Where(e => e.Patient.FullName.Contains(patientKeyword) || e.Patient.PatientCode.Contains(patientKeyword));

            if (!string.IsNullOrWhiteSpace(doctorKeyword))
                query = query.Where(e => e.Doctor.FullName.Contains(doctorKeyword));

            if (fromDate.HasValue)
                query = query.Where(e => e.ExaminationDate.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(e => e.ExaminationDate.Date <= toDate.Value.Date);

            // Sorting
            if (orderBy != null)
            {
                query = ascending ? query.OrderBy(orderBy) : query.OrderByDescending(orderBy);
            }
            else
            {
                query = query.OrderByDescending(e => e.ExaminationDate);
            }

            // Get total count
            var totalCount = await query.CountAsync();

            // Paging
            var examinations = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (examinations, totalCount);
        }

        public async Task<IEnumerable<(Patient Patient, int ExaminationCount)>> GetTopPatientsAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            var result = await QueryWithIncludes(e => e.Patient)
                .Where(e => e.ExaminationDate.Date >= fromDate.Date && e.ExaminationDate.Date <= toDate.Date)
                .GroupBy(e => e.Patient)
                .Select(g => new { Patient = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(topCount)
                .ToListAsync();

            return result.Select(x => (x.Patient, x.Count));
        }

        public async Task<IEnumerable<(string Diagnosis, int Count)>> GetTopDiagnosesAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int topCount = 10)
        {
            var query = Query();

            if (fromDate.HasValue)
                query = query.Where(e => e.ExaminationDate.Date >= fromDate.Value.Date);
            if (toDate.HasValue)
                query = query.Where(e => e.ExaminationDate.Date <= toDate.Value.Date);

            var grouped = await query
                .GroupBy(e => e.Diagnosis.Trim())
                .Select(g => new { Diagnosis = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(topCount)
                .ToListAsync();

            return grouped.Select(x => (x.Diagnosis, x.Count));
        }

        public async Task<IEnumerable<(string Symptom, int Count)>> GetTopSymptomsAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int topCount = 10)
        {
            var query = Query();

            if (fromDate.HasValue)
                query = query.Where(e => e.ExaminationDate.Date >= fromDate.Value.Date);
            if (toDate.HasValue)
                query = query.Where(e => e.ExaminationDate.Date <= toDate.Value.Date);

            var grouped = await query
                .GroupBy(e => e.Symptoms.Trim())
                .Select(g => new { Symptom = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(topCount)
                .ToListAsync();

            return grouped.Select(x => (x.Symptom, x.Count));
        }

        public async Task<Dictionary<DateTime, decimal>> GetRevenueByPeriodAsync(DateTime fromDate, DateTime toDate, string groupBy = "day")
        {
            var query = Query()
                .Where(e => e.ExaminationDate.Date >= fromDate.Date && e.ExaminationDate.Date <= toDate.Date);

            return groupBy.ToLower() switch
            {
                "day" => await query.GroupBy(e => e.ExaminationDate.Date)
                                   .Select(g => new { Date = g.Key, Revenue = g.Sum(e => e.ExaminationFee) })
                                   .OrderBy(x => x.Date)
                                   .ToDictionaryAsync(k => k.Date, v => v.Revenue),

                "month" => await query.GroupBy(e => new { e.ExaminationDate.Year, e.ExaminationDate.Month })
                                     .Select(g => new { Date = new DateTime(g.Key.Year, g.Key.Month, 1), Revenue = g.Sum(e => e.ExaminationFee) })
                                     .OrderBy(x => x.Date)
                                     .ToDictionaryAsync(k => k.Date, v => v.Revenue),

                _ => await query.GroupBy(e => e.ExaminationDate.Date)
                               .Select(g => new { Date = g.Key, Revenue = g.Sum(e => e.ExaminationFee) })
                               .ToDictionaryAsync(k => k.Date, v => v.Revenue)
            };
        }

        public async Task<bool> HasPatientExaminedTodayAsync(int patientId, DateTime date)
        {
            return await ExistsAsync(e =>
                e.PatientId == patientId &&
                e.ExaminationDate.Date == date.Date);
        }

        public async Task<Examination?> GetLatestExaminationByPatientAsync(int patientId)
        {
            return await QueryWithIncludes(e => e.Doctor, e => e.Prescriptions!)
                .Where(e => e.PatientId == patientId)
                .OrderByDescending(e => e.ExaminationDate)
                .FirstOrDefaultAsync();
        }

    }
}