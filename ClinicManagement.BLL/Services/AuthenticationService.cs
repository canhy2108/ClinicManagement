using ClinicManagement.Business.Common;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.UnitOfWork;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Business.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IRoleService _roleService;

        // Cấu hình bảo mật (có thể đưa ra appsettings sau)
        private const int MaxFailedAttempts = Constants.Security.MaxLoginAttempts;
        private const int LockoutMinutes = Constants.Security.LockoutMinutes;

        public AuthenticationService(
            IUnitOfWork unitOfWork,
            IAuditService auditService,
            IRoleService roleService)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _roleService = roleService;
        }

        #region Core Authentication

        public async Task<Result<AuthenticatedUserDto>> LoginAsync(string username, string password)
        {
            //try
            //{
                // 1.Kiểm tra tài khoản bị khóa tạm thời
                var lockedResult = await IsAccountLockedAsync(username);
                if (lockedResult.IsSuccess && lockedResult.Data)
                    return Result<AuthenticatedUserDto>.Fail(Constants.Messages.AccountLocked, "ACCOUNT_LOCKED");

                // 2. Tìm user theo username
                var userResult = await _unitOfWork.Users.GetByUsernameAsync(username);
                if (userResult == null)
                {
                    await RecordFailedLoginAsync(username);
                    return Result<AuthenticatedUserDto>.Fail(Constants.Messages.LoginFailed, "INVALID_CREDENTIALS");
                }

                // Trong method LoginAsync
                var user = await _unitOfWork.Users.GetByUsernameAsync(username);

                if (user == null || user.Password != password) // So sánh plaintext
                {
                    return Result<AuthenticatedUserDto>.Fail("Sai tên đăng nhập hoặc mật khẩu");
                }

                // 4. Kiểm tra tài khoản hoạt động
                if (!user.IsActive)
                    return Result<AuthenticatedUserDto>.Fail(Constants.Messages.AccountLocked, "ACCOUNT_DISABLED");

                // 5. Reset failed attempts
                await ResetFailedLoginAttemptsAsync(user.UserId);

                
                

                // 7. Ghi audit log đăng nhập thành công
                //await _auditService.LogAsync(user.UserId, "Login", "User", user.UserId,
                //    $"Đăng nhập thành công từ IP: (có thể lấy từ HttpContext nếu có)");

                // 8. Trả về DTO an toàn
                var authUser = new AuthenticatedUserDto
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    FullName = user.FullName,
                    Email = user.Email,
                    RoleName = user.Role.RoleName,
                    LoginTime = DateTime.Now
                };

                return Result<AuthenticatedUserDto>.Success(authUser, Constants.Messages.LoginSuccess);
            //}
            //catch (Exception ex)
            //{
            //    //await _auditService.LogAsync(0, "LoginError", "Authentication", 0, $"Lỗi đăng nhập cho {username}: {ex.Message}");
            //    return Result<AuthenticatedUserDto>.Fail("Lỗi hệ thống khi đăng nhập.", "SYSTEM_ERROR");
            //}
        }


        public async Task<Result> LogoutAsync(int userId)
        {
            await _auditService.LogAsync(userId, "Logout", "User", userId, "Đăng xuất thành công");
            return Result.Success("Đăng xuất thành công");
        }

        public async Task<Result<AuthenticatedUserDto>> RefreshLoginAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetUserWithRoleAsync(userId);
            if (user == null || !user.IsActive)
                return Result<AuthenticatedUserDto>.Fail("Phiên đăng nhập không hợp lệ hoặc đã hết hạn.");

            var permissionsResult = await _roleService.GetRolePermissionsAsync(user.RoleId);
            var permissions = permissionsResult.IsSuccess ? permissionsResult.Data! : new List<string>();

            var authUser = new AuthenticatedUserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                RoleName = user.Role.RoleName,
                Permissions = permissions
            };

            return Result<AuthenticatedUserDto>.Success(authUser);
        }

        #endregion

        #region Permission & Role Checking

        public async Task<Result<bool>> HasPermissionAsync(int userId, string permission)
        {
            var user = await _unitOfWork.Users.GetUserWithRoleAsync(userId);
            if (user == null || !user.IsActive)
                return Result<bool>.Success(false);

            // Admin có tất cả quyền
            if (user.Role.RoleName == "Admin")
                return Result<bool>.Success(true);

            var permissionsResult = await _roleService.GetRolePermissionsAsync(user.RoleId);
            if (!permissionsResult.IsSuccess)
                return Result<bool>.Success(false);

            return Result<bool>.Success(permissionsResult.Data!.Contains(permission));
        }

        public async Task<bool> IsInRoleAsync(int userId, string roleName)
        {
            try
            {
                var user = await _unitOfWork.Users.GetUserWithRoleAsync(userId);
                if (user == null)
                    return false;

                return user.Role != null && user.Role.RoleName == roleName;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Result<List<string>>> GetUserPermissionsAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetUserWithRoleAsync(userId);
            if (user == null)
                return Result<List<string>>.Fail("Người dùng không tồn tại.");

            if (user.Role.RoleName == "Admin")
                return Result<List<string>>.Success(new List<string>
                {
                    "ManagePatients", "ManageDoctors", "CanCreateExamination",
                    "CanManageMedicine", "ViewReports", "ManageUsers", "ManageRoles"
                });

            return await _roleService.GetRolePermissionsAsync(user.RoleId);
        }

        public async Task<Result<bool>> IsAdminAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetUserWithRoleAsync(userId);
            return Result<bool>.Success(user?.Role.RoleName == "Admin");
        }

        public async Task<Result<bool>> IsDoctorAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetUserWithRoleAsync(userId);
            return Result<bool>.Success(user?.Role.RoleName == "Doctor");
        }

        #endregion

        #region Session & Security

        public async Task<Result> RecordFailedLoginAsync(string username)
        {
            // Có thể lưu vào bảng LoginAttempt hoặc dùng cache
            // Ở đây giả lập: nếu > MaxFailedAttempts thì lock
            // Thực tế nên có bảng LoginAttempt với Username, FailedCount, LastAttempt
            // Để đơn giản, ta chỉ ghi audit
            await _auditService.LogAsync(0, "FailedLogin", "Authentication", 0, $"Đăng nhập thất bại: {username}");
            return Result.Success();
        }

        public async Task ResetFailedLoginAttemptsAsync(int userId)
        {
            // Reset counter nếu có
            await Task.CompletedTask;
        }

        public async Task<Result<bool>> IsAccountLockedAsync(string username)
        {
            // Kiểm tra lock tạm thời (thực tế dùng bảng LoginAttempt + thời gian)
            // Ở đây trả false để đơn giản
            return Result<bool>.Success(false);
        }

        #endregion

        #region Current User Context

        public async Task<Result<AuthenticatedUserDto>> GetCurrentUserAsync(int userId)
        {
            var loginResult = await RefreshLoginAsync(userId);
            return loginResult;
        }

        #endregion

        #region Helper Methods

        // Các helper methods có thể thêm ở đây

        #endregion
    }
}