using ClinicManagement.Data.Interfaces;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ClinicManagement.Data.Repositories
{
    public class DoctorRepository : Repository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext context) : base(context)
        {
        }

        private async Task<Doctor?> GetByIdSimpleAsync(int doctorId)
        {
            return await base.GetByIdAsync(doctorId);  // Gọi method base từ Repository<Doctor>
        }

        // Method chính với tùy chọn include
        public async Task<Doctor?> GetByIdAsync(int doctorId, bool includeDetails = false)
        {
            if (!includeDetails)
            {
                return await GetByIdSimpleAsync(doctorId);  // Gọi method riêng, không đệ quy
            }

            return await _context.Doctors
                .Include(d => d.Examinations)
                .ThenInclude(e => e.Patient)
                .Include(d => d.UserAccount)
                .FirstOrDefaultAsync(d => d.DoctorId == doctorId);
        }

        public async Task<Doctor?> GetByCodeAsync(string doctorCode)
        {
            return await FirstOrDefaultAsync(d => d.DoctorCode == doctorCode.Trim());
        }

        public async Task<Doctor?> GetByPhoneAsync(string phone)
        {
            return await FirstOrDefaultAsync(d => d.Phone == phone.Trim());
        }

        public async Task<Doctor?> GetByEmailAsync(string email)
        {
            return await FirstOrDefaultAsync(d => d.Email == email.Trim().ToLower());
        }

        public async Task<Doctor?> GetByUserIdAsync(int userId)
        {
            return await FirstOrDefaultAsync(d => d.UserAccount != null && d.UserAccount.UserId == userId);
        }

        public async Task<IEnumerable<Doctor>> SearchAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return await GetAllAsync();

            keyword = keyword.Trim().ToLower();

            return await FindAsync(d =>
                d.FullName.ToLower().Contains(keyword) ||
                d.DoctorCode.ToLower().Contains(keyword) ||
                d.Specialty.ToLower().Contains(keyword) ||
                d.Phone.Contains(keyword) ||
                d.Email.ToLower().Contains(keyword));
        }

        public async Task<IEnumerable<Doctor>> AdvancedSearchAsync(
            string? keyword = null,
            string? specialty = null,
            int? minYearsOfExperience = null,
            int? maxYearsOfExperience = null,
            bool? isActive = null)
        {
            var query = Query();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(d =>
                    d.FullName.ToLower().Contains(keyword) ||
                    d.DoctorCode.ToLower().Contains(keyword) ||
                    d.Specialty.ToLower().Contains(keyword) ||
                    d.Phone.Contains(keyword) ||
                    d.Email.ToLower().Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(specialty))
                query = query.Where(d => d.Specialty.ToLower() == specialty.Trim().ToLower());

            if (isActive.HasValue)
                query = query.Where(d => d.IsActive == isActive.Value);

            return await query.OrderBy(d => d.FullName).ToListAsync();
        }

        public async Task<(IEnumerable<Doctor> Items, int TotalCount)> GetPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            string? searchKeyword = null,
            string? specialty = null,
            int? minYearsOfExperience = null,
            int? maxYearsOfExperience = null,
            bool? isActive = null,
            string? sortBy = null,
            bool ascending = true)
        {
            var query = Query();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                searchKeyword = searchKeyword.Trim().ToLower();
                query = query.Where(d =>
                    d.FullName.ToLower().Contains(searchKeyword) ||
                    d.DoctorCode.ToLower().Contains(searchKeyword) ||
                    d.Specialty.ToLower().Contains(searchKeyword));
            }

            if (!string.IsNullOrWhiteSpace(specialty))
                query = query.Where(d => d.Specialty.ToLower() == specialty.Trim().ToLower());

            if (isActive.HasValue)
                query = query.Where(d => d.IsActive == isActive.Value);

            // Get total count
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = ApplySorting(query, sortBy, ascending);

            // Apply paging
            var items = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        private IQueryable<Doctor> ApplySorting(IQueryable<Doctor> query, string? sortBy, bool ascending)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
                sortBy = "FullName";

            return sortBy.ToLower() switch
            {
                "doctorcode" => ascending ? query.OrderBy(d => d.DoctorCode) : query.OrderByDescending(d => d.DoctorCode),
                "specialty" => ascending ? query.OrderBy(d => d.Specialty) : query.OrderByDescending(d => d.Specialty),
                "createdat" => ascending ? query.OrderBy(d => d.CreatedAt) : query.OrderByDescending(d => d.CreatedAt),
                "isactive" => ascending ? query.OrderBy(d => d.IsActive) : query.OrderByDescending(d => d.IsActive),
                _ => ascending ? query.OrderBy(d => d.FullName) : query.OrderByDescending(d => d.FullName)
            };
        }

        public async Task<bool> ExistsAsync(string fullName, string specialty)
        {
            return await ExistsAsync(d =>
                d.FullName.Trim().ToLower() == fullName.Trim().ToLower() &&
                d.Specialty.Trim().ToLower() == specialty.Trim().ToLower());
        }

        public async Task<string> GenerateNewDoctorCodeAsync()
        {
            var lastDoctor = await Query()
                .Where(d => d.DoctorCode.StartsWith("BS"))
                .OrderByDescending(d => d.DoctorCode)
                .FirstOrDefaultAsync();

            if (lastDoctor == null || string.IsNullOrEmpty(lastDoctor.DoctorCode))
                return "BS00001";

            if (int.TryParse(lastDoctor.DoctorCode.Substring(2), out int lastNumber))
                return $"BS{(lastNumber + 1):00000}";

            return "BS00001";
        }

        public async Task<IEnumerable<Doctor>> GetActiveDoctorsAsync()
        {
            return await FindAsync(d => d.IsActive, q => q.OrderBy(d => d.FullName));
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsWithExaminationsOnDateAsync(DateTime date)
        {
            return await _context.Doctors
                .Include(d => d.Examinations)
                .Where(d => d.Examinations.Any(e => e.ExaminationDate.Date == date.Date))
                .OrderBy(d => d.FullName)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetDoctorSpecialtyStatisticsAsync()
        {
            return await Query()
                .Where(d => d.IsActive)
                .GroupBy(d => d.Specialty)
                .Select(g => new { Specialty = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Specialty, x => x.Count);
        }

        public async Task<IEnumerable<(Doctor Doctor, int ExaminationCount)>> GetTopBusyDoctorsAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            var result = await _context.Doctors
                .Include(d => d.Examinations)
                .Where(d => d.Examinations.Any(e =>
                    e.ExaminationDate.Date >= fromDate.Date &&
                    e.ExaminationDate.Date <= toDate.Date))
                .Select(d => new
                {
                    Doctor = d,
                    Count = d.Examinations.Count(e =>
                        e.ExaminationDate.Date >= fromDate.Date &&
                        e.ExaminationDate.Date <= toDate.Date)
                })
                .OrderByDescending(x => x.Count)
                .Take(topCount)
                .ToListAsync();

            return result.Select(x => (x.Doctor, x.Count));
        }

        public async Task<Doctor?> GetDoctorWithFullHistoryAsync(int doctorId)
        {
            return await _context.Doctors
                .Include(d => d.Examinations)
                    .ThenInclude(e => e.Patient)
                .Include(d => d.Examinations)
                    .ThenInclude(e => e.Prescriptions)
                        .ThenInclude(p => p.Medicine)
                .Include(d => d.UserAccount)
                .FirstOrDefaultAsync(d => d.DoctorId == doctorId);
        }

        public async Task<Doctor?> GetWithExaminationsAsync(int doctorId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Doctors
                .Include(d => d.Examinations)
                    .ThenInclude(e => e.Patient)
                .Where(d => d.DoctorId == doctorId);

            if (fromDate.HasValue)
                query = query.Where(d => d.Examinations.Any(e => e.ExaminationDate >= fromDate.Value));

            if (toDate.HasValue)
                query = query.Where(d => d.Examinations.Any(e => e.ExaminationDate <= toDate.Value));

            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Doctor>> GetRecentlyModifiedAsync(int count = 10)
        {
            return await Query()
                .OrderByDescending(d => d.UpdatedAt ?? d.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(bool? isActive = null)
        {
            var query = Query();

            if (isActive.HasValue)
                query = query.Where(d => d.IsActive == isActive.Value);

            return await query.CountAsync();
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsBySpecialtyAsync(string specialty)
        {
            return await FindAsync(d =>
                d.Specialty.ToLower() == specialty.Trim().ToLower() &&
                d.IsActive,
                q => q.OrderBy(d => d.FullName));
        }

        public async Task<IEnumerable<Doctor>> GetAvailableDoctorsAsync(DateTime date, TimeSpan time)
        {
            // This is a simplified version. In real scenario, you'd check against schedule
            var doctors = await GetActiveDoctorsAsync();

            // Check if doctor has examinations at that time
            var busyDoctors = await _context.Examinations
                .Where(e => e.ExaminationDate.Date == date.Date)
                .Select(e => e.DoctorId)
                .Distinct()
                .ToListAsync();

            return doctors.Where(d => !busyDoctors.Contains(d.DoctorId));
        }
    }
}