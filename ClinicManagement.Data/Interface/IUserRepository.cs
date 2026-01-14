// ClinicManagement.Data/Interfaces/IUserRepository.cs
using ClinicManagement.Entities;
using System.Linq.Expressions;

namespace ClinicManagement.Data.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        // === Các method đặc thù cho User (quản lý tài khoản, phân quyền, audit) ===

        /// <summary>
        /// Lấy người dùng theo tên đăng nhập (Username)
        /// </summary>
        Task<User?> GetByUsernameAsync(string username);

        /// <summary>
        /// Lấy người dùng theo email
        /// </summary>
        Task<User?> GetByEmailAsync(string email);

        /// <summary>
        /// Kiểm tra đăng nhập (username + password hash)
        /// </summary>
        Task<User?> ValidateLoginAsync(string username, string passwordHash);

        /// <summary>
        /// Lấy người dùng kèm thông tin vai trò (Role)
        /// </summary>
        Task<User?> GetUserWithRoleAsync(int userId);

        /// <summary>
        /// Lấy danh sách người dùng kèm vai trò
        /// </summary>
        Task<IEnumerable<User>> GetAllWithRolesAsync();

        /// <summary>
        /// Tìm kiếm người dùng nâng cao
        /// </summary>
        Task<IEnumerable<User>> AdvancedSearchAsync(
            string? keyword = null,
            int? roleId = null,
            bool? isActive = null,
            DateTime? createdFrom = null,
            DateTime? createdTo = null);

        /// <summary>
        /// Lấy danh sách người dùng phân trang + tổng số
        /// </summary>
        Task<(IEnumerable<User> Users, int TotalCount)> GetUsersPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            string? searchKeyword = null,
            int? roleId = null,
            bool? isActive = null,
            Expression<Func<User, object>>? orderBy = null,
            bool ascending = true,
            bool includeRole = true);

        /// <summary>
        /// Kiểm tra username đã tồn tại chưa
        /// </summary>
        Task<bool> IsUsernameExistAsync(string username);

        /// <summary>
        /// Kiểm tra email đã tồn tại chưa
        /// </summary>
        Task<bool> IsEmailExistAsync(string email);

        /// <summary>
        /// Lấy danh sách người dùng hoạt động (IsActive = true)
        /// </summary>
        Task<IEnumerable<User>> GetActiveUsersAsync();

        /// <summary>
        /// Lấy danh sách người dùng theo vai trò
        /// </summary>
        Task<IEnumerable<User>> GetUsersByRoleAsync(int roleId);

        /// <summary>
        /// Thống kê số lượng người dùng theo vai trò
        /// </summary>
        Task<Dictionary<string, int>> GetUserCountByRoleAsync();

        /// <summary>
        /// Thống kê hoạt động đăng nhập gần đây (người dùng đăng nhập nhiều nhất)
        /// </summary>
        Task<IEnumerable<(User User, int LoginCount)>> GetTopActiveUsersAsync(
            DateTime fromDate,
            DateTime toDate,
            int topCount = 10);

        /// <summary>
        /// Lấy nhật ký hoạt động (AuditLog) của một người dùng
        /// </summary>
        Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(
            int userId,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? action = null);

        /// <summary>
        /// Đổi mật khẩu (cập nhật PasswordHash)
        /// </summary>
        Task<bool> ChangePasswordAsync(int userId, string newPasswordHash);

        /// <summary>
        /// Khóa/Kích hoạt tài khoản
        /// </summary>
        Task<bool> ToggleUserActiveStatusAsync(int userId);

        /// <summary>
        /// Lấy người dùng kèm toàn bộ audit log (cho admin xem lịch sử thao tác)
        /// </summary>
        Task<User?> GetUserWithFullAuditAsync(int userId);
        Task<User?> GetUserWithRolesAsync(int userId);
    }
}