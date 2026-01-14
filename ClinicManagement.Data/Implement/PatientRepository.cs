using ClinicManagement.Entities;
using ClinicManagement.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagement.Data.Repositories
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        public PatientRepository(ClinicDbContext context) : base(context)
        {
        }

        public IQueryable<Patient> GetQueryable()
        {
            return _dbSet.AsQueryable();  // Hoặc _context.Patients.AsQueryable();
        }

        public async Task<Patient?> GetByPatientCodeAsync(string patientCode)
        {
            return await Query()
                .FirstOrDefaultAsync(p => p.PatientCode == patientCode.Trim().ToUpper());
        }

        public async Task<Patient?> GetByPhoneAsync(string phone)
        {
            return await Query()
                .FirstOrDefaultAsync(p => p.Phone == phone.Trim());
        }

        public async Task<Patient?> GetByEmailAsync(string email)
        {
            return await Query()
                .FirstOrDefaultAsync(p => p.Email == email.Trim());
        }

        public async Task<Patient?> GetByIdentityNumberAsync(string identityNumber)
        {
            // Giả sử sau này có thêm trường IdentityNumber
            // Hiện tại trả về null vì chưa có trong model
            return null;
        }

        public async Task<string> GenerateNewPatientCodeAsync()
        {
            var lastPatient = await Query()
                .Where(p => p.PatientCode.StartsWith("BN"))
                .OrderByDescending(p => p.PatientCode)
                .FirstOrDefaultAsync();

            if (lastPatient == null || string.IsNullOrEmpty(lastPatient.PatientCode))
                return "BN00001";

            var lastCode = lastPatient.PatientCode;
            if (lastCode.StartsWith("BN") && lastCode.Length > 2)
            {
                if (int.TryParse(lastCode.Substring(2), out int number))
                {
                    return $"BN{(number + 1):00000}";
                }
            }

            return "BN00001";
        }

        public async Task<IEnumerable<Patient>> AdvancedSearchAsync(
            string? keyword = null,
            string? gender = null,
            DateTime? fromBirthDate = null,
            DateTime? toBirthDate = null,
            string? bloodType = null,
            bool? hasAllergy = null)
        {
            var query = Query();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(p =>
                    p.FullName.ToLower().Contains(keyword) ||
                    p.PatientCode.ToLower().Contains(keyword) ||
                    p.Phone.Contains(keyword) ||
                    (p.Email != null && p.Email.ToLower().Contains(keyword)));
            }

            if (!string.IsNullOrWhiteSpace(gender))
                query = query.Where(p => p.Gender == gender.Trim());

            if (fromBirthDate.HasValue)
                query = query.Where(p => p.DateOfBirth >= fromBirthDate.Value.Date);

            if (toBirthDate.HasValue)
                query = query.Where(p => p.DateOfBirth <= toBirthDate.Value.Date);

            if (!string.IsNullOrWhiteSpace(bloodType))
                query = query.Where(p => p.BloodType == bloodType.Trim());

            if (hasAllergy.HasValue)
            {
                if (hasAllergy.Value)
                    query = query.Where(p => !string.IsNullOrEmpty(p.AllergyInfo));
                else
                    query = query.Where(p => string.IsNullOrEmpty(p.AllergyInfo));
            }

            return await query.OrderBy(p => p.FullName).ToListAsync();
        }

        public async Task<(IEnumerable<Patient> Patients, int TotalCount)> GetPatientsPagedAsync(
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
            bool ascending = true)
        {
            var query = Query();

            // Áp dụng filters
            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                searchKeyword = searchKeyword.Trim().ToLower();
                query = query.Where(p =>
                    p.FullName.ToLower().Contains(searchKeyword) ||
                    p.PatientCode.ToLower().Contains(searchKeyword) ||
                    p.Phone.Contains(searchKeyword) ||
                    (p.Email != null && p.Email.ToLower().Contains(searchKeyword)));
            }

            if (!string.IsNullOrWhiteSpace(gender))
                query = query.Where(p => p.Gender == gender.Trim());

            if (fromBirthDate.HasValue)
                query = query.Where(p => p.DateOfBirth >= fromBirthDate.Value.Date);

            if (toBirthDate.HasValue)
                query = query.Where(p => p.DateOfBirth <= toBirthDate.Value.Date);

            if (!string.IsNullOrWhiteSpace(bloodType))
                query = query.Where(p => p.BloodType == bloodType.Trim());

            if (hasAllergy.HasValue)
            {
                if (hasAllergy.Value)
                    query = query.Where(p => !string.IsNullOrEmpty(p.AllergyInfo));
                else
                    query = query.Where(p => string.IsNullOrEmpty(p.AllergyInfo));
            }

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            // Lấy tổng số bản ghi
            var totalCount = await query.CountAsync();

            // Áp dụng ordering
            if (orderBy != null)
            {
                query = ascending ? query.OrderBy(orderBy) : query.OrderByDescending(orderBy);
            }
            else
            {
                query = query.OrderBy(p => p.FullName);
            }

            // Áp dụng phân trang
            var patients = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (patients, totalCount);
        }

        public async Task<IEnumerable<Patient>> GetPatientsWithExaminationInRangeAsync(
            DateTime fromDate, DateTime toDate)
        {
            return await Query()
                .Include(p => p.Examinations)
                .Where(p => p.Examinations.Any(e =>
                    e.ExaminationDate.Date >= fromDate.Date &&
                    e.ExaminationDate.Date <= toDate.Date))
                .Distinct()
                .ToListAsync();
        }

        public async Task<bool> IsPatientExistAsync(string fullName, DateTime dateOfBirth, string? phone = null)
        {
            var query = Query().Where(p =>
                p.FullName.Trim().ToLower() == fullName.Trim().ToLower() &&
                p.DateOfBirth.Date == dateOfBirth.Date);

            if (!string.IsNullOrWhiteSpace(phone))
                query = query.Where(p => p.Phone == phone.Trim());

            return await query.AnyAsync();
        }

        public async Task<Patient?> GetPatientWithFullHistoryAsync(int patientId)
        {
            return await Query()
                .Include(p => p.Examinations)
                    .ThenInclude(e => e.Prescriptions)
                        .ThenInclude(p => p.Medicine)
                .FirstOrDefaultAsync(p => p.PatientId == patientId);
        }

        public async Task<Dictionary<string, int>> GetPatientGenderStatisticsAsync()
        {
            return await Query()
                .GroupBy(p => string.IsNullOrEmpty(p.Gender) ? "Không xác định" : p.Gender)
                .Select(g => new { Gender = g.Key, Count = g.Count() })
                .ToDictionaryAsync(k => k.Gender, v => v.Count);
        }

        public async Task<Dictionary<string, int>> GetNewPatientsByMonthAsync(int year)
        {
            return await Query()
                .Where(p => p.CreatedAt.Year == year)
                .GroupBy(p => p.CreatedAt.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .OrderBy(x => x.Month)
                .ToDictionaryAsync(
                    k => $"Tháng {k.Month}/{year}",
                    v => v.Count);
        }

        public async Task<IEnumerable<Patient>> SearchAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return await Query()
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.FullName)
                    .Take(20)
                    .ToListAsync();
            }

            var lowerKeyword = keyword.Trim().ToLower();

            return await Query()
                .Where(p => p.IsActive &&
                           (p.FullName.ToLower().Contains(lowerKeyword) ||
                            p.PatientCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            p.Phone.Contains(keyword) ||
                            (p.Email != null && p.Email.ToLower().Contains(lowerKeyword))))
                .OrderBy(p => p.FullName)
                .Take(50)
                .ToListAsync();
        }

        // Phương thức hỗ trợ để tái sử dụng query
        private IQueryable<Patient> QueryWithIncludes(params string[] includes)
        {
            var query = _context.Set<Patient>().AsQueryable();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query;
        }

        // Phương thức hỗ trợ FirstOrDefault với predicate
        private async Task<Patient?> FirstOrDefaultAsync(Expression<Func<Patient, bool>> predicate)
        {
            return await Query().FirstOrDefaultAsync(predicate);
        }

        public async Task<(List<Patient> Data, int Total)> GetPatientsPagedAsync(
    int pageIndex,
    int pageSize,
    string? searchKeyword,
    string? gender,
    bool? isActive)
        {
            var query = Query().AsNoTracking();

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                query = query.Where(p =>
                    p.FullName.Contains(searchKeyword) ||
                    p.Phone.Contains(searchKeyword) ||
                    p.PatientCode.Contains(searchKeyword));
            }

            if (!string.IsNullOrEmpty(gender))
                query = query.Where(p => p.Gender == gender);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            var total = await query.CountAsync();

            var data = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Include(p => p.Examinations)
                .ToListAsync();

            return (data, total);
        }

    }
}