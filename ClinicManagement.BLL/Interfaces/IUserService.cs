using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Entities;
using System.Linq.Expressions;

namespace ClinicManagement.Business.Interfaces
{
    public interface IUserService
    {
        #region Authentication & Authorization

        /// <summary>
        /// Đăng nhập hệ thống (trả về User đầy đủ + Role)
        /// </summary>
        Task<Result<User>> LoginAsync(string username, string passwordHash);

        /// <summary>
        /// Đăng xuất (ghi audit log)
        /// </summary>
        Task<Result> LogoutAsync(int userId);

        /// <summary>
        /// Kiểm tra quyền cụ thể của người dùng
        /// </summary>
        Task<Result<bool>> HasPermissionAsync(int userId, string permission);

        /// <summary>
        /// Lấy danh sách quyền của người dùng hiện tại
        /// </summary>
        Task<Result<List<string>>> GetUserPermissionsAsync(int userId);

        #endregion

        #region User Management (CRUD)

        /// <summary>
        /// Tạo tài khoản người dùng mới
        /// </summary>
        Task<Result<User>> CreateUserAsync(UserCreateDto user, string plainPassword, int currentUserId);

        /// <summary>
        /// Cập nhật thông tin người dùng (không đổi mật khẩu)
        /// </summary>
        Task<Result<User>> UpdateUserAsync(int userId, User user, int currentUserId);

        /// <summary>
        /// Đổi mật khẩu
        /// </summary>
        Task<Result> ChangePasswordAsync(int userId, string oldPasswordHash, string newPasswordHash, int currentUserId);

        /// <summary>
        /// Khóa / Mở khóa tài khoản
        /// </summary>
        Task<Result> ToggleUserActiveAsync(int userId, bool isActive, int currentUserId);

        /// <summary>
        /// Xóa người dùng (soft delete nếu có audit log)
        /// </summary>
        Task<Result> DeleteUserAsync(int userId, int currentUserId);

        #endregion

        #region Query Operations

        /// <summary>
        /// Lấy người dùng kèm Role và AuditLog gần nhất
        /// </summary>
        Task<Result<User>> GetUserWithDetailsAsync(int userId);

        /// <summary>
        /// Lấy danh sách người dùng phân trang + lọc
        /// </summary>
        Task<PagedResult<IEnumerable<User>>> GetUsersPagedAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            string? searchKeyword = null,
            int? roleId = null,
            bool? isActive = null,
            Expression<Func<User, object>>? orderBy = null,
            bool ascending = true,
            bool includeRole = true);

        /// <summary>
        /// Tìm kiếm nhanh người dùng
        /// </summary>
        Task<Result<IEnumerable<User>>> SearchUsersAsync(string keyword, int limit = 10);

        /// <summary>
        /// Lấy người dùng theo username
        /// </summary>
        Task<Result<User>> GetUserByUsernameAsync(string username);

        /// <summary>
        /// Lấy danh sách người dùng theo vai trò
        /// </summary>
        Task<Result<IEnumerable<User>>> GetUsersByRoleAsync(int roleId);

        #endregion

        #region Audit & Activity

        /// <summary>
        /// Lấy nhật ký hoạt động của người dùng
        /// </summary>
        Task<PagedResult<IEnumerable<AuditLog>>> GetUserAuditLogsAsync(
            int userId,
            int pageIndex = 1,
            int pageSize = 20,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? action = null);

        /// <summary>
        /// Top người dùng hoạt động nhiều nhất (dựa trên audit log)
        /// </summary>
        Task<Result<IEnumerable<(User User, int ActionCount)>>> GetTopActiveUsersAsync(
            DateTime fromDate,
            DateTime toDate,
            int topCount = 10);

        #endregion

        #region Statistics

        /// <summary>
        /// Thống kê số lượng người dùng theo vai trò
        /// </summary>
        Task<Result<Dictionary<string, int>>> GetUserCountByRoleAsync();

        /// <summary>
        /// Thống kê hoạt động đăng nhập theo thời gian
        /// </summary>
        Task<Result<Dictionary<DateTime, int>>> GetLoginStatsByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "day");

        #endregion
    }
}