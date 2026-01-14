// ClinicManagement.Data/Repositories/UserRepository.cs
using ClinicManagement.Entities;
using ClinicManagement.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagement.Data.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ClinicDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await FirstOrDefaultAsync(u => u.Username == username.Trim(),
                u => u.Role);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await FirstOrDefaultAsync(u => u.Email == email.Trim(),
                u => u.Role);
        }

        public async Task<User?> ValidateLoginAsync(string username, string passwordHash)
        {
            return await FirstOrDefaultAsync(u =>
                u.Username == username.Trim() &&
                u.Password == passwordHash &&
                u.IsActive,
                u => u.Role);
        }

        public async Task<User?> GetUserWithRoleAsync(int userId)
        {
            return await FirstOrDefaultAsync(
                u => u.UserId == userId,
                u => u.Role);
        }

        public async Task<IEnumerable<User>> GetAllWithRolesAsync()
        {
            return await FindAsync(
                predicate: null,
                orderBy: q => q.OrderBy(u => u.FullName),
                includes: u => u.Role,
                tracking: false);
        }

        public async Task<IEnumerable<User>> AdvancedSearchAsync(
            string? keyword = null,
            int? roleId = null,
            bool? isActive = null,
            DateTime? createdFrom = null,
            DateTime? createdTo = null)
        {
            var query = QueryWithIncludes(u => u.Role);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(u =>
                    u.FullName.ToLower().Contains(keyword) ||
                    u.Username.ToLower().Contains(keyword) ||
                    u.Email.ToLower().Contains(keyword));
            }

            if (roleId.HasValue)
                query = query.Where(u => u.RoleId == roleId.Value);

            if (isActive.HasValue)
                query = query.Where(u => u.IsActive == isActive.Value);

            if (createdFrom.HasValue)
                query = query.Where(u => u.CreatedAt.Date >= createdFrom.Value.Date);

            if (createdTo.HasValue)
                query = query.Where(u => u.CreatedAt.Date <= createdTo.Value.Date);

            return await query.OrderBy(u => u.FullName).ToListAsync();
        }

        public async Task<(IEnumerable<User> Users, int TotalCount)> GetUsersPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            string? searchKeyword = null,
            int? roleId = null,
            bool? isActive = null,
            Expression<Func<User, object>>? orderBy = null,
            bool ascending = true,
            bool includeRole = true)
        {
            Expression<Func<User, bool>>? predicate = null;

            if (!string.IsNullOrWhiteSpace(searchKeyword) || roleId.HasValue || isActive.HasValue)
            {
                predicate = u =>
                    (string.IsNullOrWhiteSpace(searchKeyword) ||
                     u.FullName.ToLower().Contains(searchKeyword.Trim().ToLower()) ||
                     u.Username.Contains(searchKeyword) ||
                     u.Email.Contains(searchKeyword)) &&
                    (!roleId.HasValue || u.RoleId == roleId.Value) &&
                    (!isActive.HasValue || u.IsActive == isActive.Value);
            }

            Func<IQueryable<User>, IOrderedQueryable<User>>? orderFunc =
                orderBy != null
                    ? (ascending ? q => q.OrderBy(orderBy) : q => q.OrderByDescending(orderBy))
                    : q => q.OrderBy(u => u.FullName);

            var includes = includeRole ? new Expression<Func<User, object>>[] { u => u.Role } : null;

            return await FindWithPagingAsync(
                predicate: predicate,
                orderBy: orderFunc,
                pageIndex: pageIndex,
                pageSize: pageSize,
                includes: includes,     
                tracking: false);
        }

        public async Task<bool> IsUsernameExistAsync(string username)
        {
            return await ExistsAsync(u => u.Username == username.Trim());
        }

        public async Task<bool> IsEmailExistAsync(string email)
        {
            return await ExistsAsync(u => u.Email == email.Trim());
        }

        public async Task<IEnumerable<User>> GetActiveUsersAsync()
        {
            return await FindAsync(
                predicate: u => u.IsActive,
                orderBy: q => q.OrderBy(u => u.FullName),
                includes: u => u.Role,
                tracking: false);
        }

        public async Task<IEnumerable<User>> GetUsersByRoleAsync(int roleId)
        {
            return await FindAsync(
                predicate: u => u.RoleId == roleId,
                orderBy: q => q.OrderBy(u => u.FullName),
                includes: u => u.Role,
                tracking: false);
        }

        public async Task<Dictionary<string, int>> GetUserCountByRoleAsync()
        {
            return await QueryWithIncludes(u => u.Role)
                .GroupBy(u => u.Role.RoleName)
                .Select(g => new { RoleName = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToDictionaryAsync(k => k.RoleName, v => v.Count);
        }

        public async Task<IEnumerable<(User User, int LoginCount)>> GetTopActiveUsersAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            // Giả sử bạn có bảng LoginHistory hoặc dùng AuditLog với Action = "Login"
            var result = await _context.AuditLogs
                .Where(l => l.Action == "Login" &&
                            l.Timestamp.Date >= fromDate.Date &&
                            l.Timestamp.Date <= toDate.Date)
                .GroupBy(l => l.User)
                .Select(g => new { User = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(topCount)
                .ToListAsync();

            return result.Select(x => (x.User, x.Count));
        }

        public async Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(
            int userId,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? action = null)
        {
            var query = _context.AuditLogs
                .Where(l => l.UserId == userId);

            if (fromDate.HasValue)
                query = query.Where(l => l.Timestamp >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(l => l.Timestamp <= toDate.Value);

            if (!string.IsNullOrWhiteSpace(action))
                query = query.Where(l => l.Action.Contains(action.Trim()));

            return await query
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task<bool> ChangePasswordAsync(int userId, string newPasswordHash)
        {
            var user = await GetByIdAsync(userId);
            if (user == null) return false;

            user.Password = newPasswordHash;
            user.UpdatedAt = DateTime.Now;

            await UpdateAsync(user);
            return true;
        }

        public async Task<bool> ToggleUserActiveStatusAsync(int userId)
        {
            var user = await GetByIdAsync(userId);
            if (user == null) return false;

            user.IsActive = !user.IsActive;
            user.UpdatedAt = DateTime.Now;

            await UpdateAsync(user);
            return true;
        }

        public async Task<User?> GetUserWithFullAuditAsync(int userId)
        {
            return await FirstOrDefaultAsync(
                u => u.UserId == userId,
                u => u.Role,
                u => u.AuditLogs!.OrderByDescending(a => a.Timestamp));
        }

        public async Task<User?> GetUserWithRolesAsync(int userId)
        {
            return await FirstOrDefaultAsync(
                u => u.UserId == userId,
                u => u.Role);
        }
    }
}