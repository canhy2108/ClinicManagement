// ClinicManagement.Business/Interfaces/IAuthenticationService.cs
using ClinicManagement.Business.Common;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.Interfaces
{
    public interface IAuthenticationService
    {
        #region Core Authentication

        /// <summary>
        /// Đăng nhập hệ thống (kiểm tra username + password + trạng thái tài khoản)
        /// Trả về User đầy đủ + Role + Permissions
        /// </summary>
        Task<Result<AuthenticatedUserDto>> LoginAsync(string username, string passwordHash);

        /// <summary>
        /// Đăng xuất (ghi audit log, có thể invalidate token nếu dùng JWT sau này)
        /// </summary>
        Task<Result> LogoutAsync(int userId);

        /// <summary>
        /// Làm mới phiên đăng nhập (refresh token - mở rộng sau)
        /// </summary>
        Task<Result<AuthenticatedUserDto>> RefreshLoginAsync(int userId);

        #endregion

        #region Permission & Role Checking

        /// <summary>
        /// Kiểm tra người dùng có quyền cụ thể không (dùng trong tất cả service)
        /// </summary>
        Task<Result<bool>> HasPermissionAsync(int userId, string permission);

        /// <summary>
        /// Lấy toàn bộ danh sách quyền của người dùng hiện tại
        /// </summary>
        Task<Result<List<string>>> GetUserPermissionsAsync(int userId);

        /// <summary>
        /// Kiểm tra người dùng có phải Admin không
        /// </summary>
        Task<Result<bool>> IsAdminAsync(int userId);

        /// <summary>
        /// Kiểm tra người dùng có phải bác sĩ không (dùng cho tính năng riêng)
        /// </summary>
        Task<Result<bool>> IsDoctorAsync(int userId);

        #endregion

        #region Session & Security

        /// <summary>
        /// Ghi nhận hoạt động đăng nhập thất bại (để lock account sau N lần)
        /// </summary>
        Task<Result> RecordFailedLoginAsync(string username);

        /// <summary>
        /// Reset số lần đăng nhập thất bại khi login thành công
        /// </summary>
        Task ResetFailedLoginAttemptsAsync(int userId);

        /// <summary>
        /// Kiểm tra tài khoản có bị khóa tạm thời không
        /// </summary>
        Task<Result<bool>> IsAccountLockedAsync(string username);

        #endregion

        #region Current User Context (dùng trong UI)

        /// <summary>
        /// Lấy thông tin người dùng hiện tại (sau khi login)
        /// </summary>
        Task<Result<AuthenticatedUserDto>> GetCurrentUserAsync(int userId);

        Task<bool> IsInRoleAsync(int userId, string roleName);

        // Lấy danh sách vai trò của user
        
    }

    #endregion
}

    // DTO trả về khi login thành công – tách biệt Entity để an toàn
    public class AuthenticatedUserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public List<string> Permissions { get; set; } = new();
        public DateTime LoginTime { get; set; } = DateTime.Now;
        public bool IsAdmin => RoleName == "Admin";
        public bool IsDoctor => RoleName == "Doctor";
    }
