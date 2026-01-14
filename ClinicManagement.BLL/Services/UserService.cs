using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.UnitOfWork;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml.Packaging.Ionic.Zip;

namespace ClinicManagement.Business.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;

        public UserService(IUnitOfWork unitOfWork, IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
        }

        #region Authentication & Authorization

        public async Task<Result<User>> LoginAsync(string username, string passwordHash)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(username);
            if (user == null)
                return Result<User>.Fail(Constants.Messages.LoginFailed, "INVALID_CREDENTIALS");

            if (!user.IsActive)
                return Result<User>.Fail(Constants.Messages.AccountLocked, "ACCOUNT_LOCKED");

            if (user.Password != passwordHash) // Trong thực tế dùng BCrypt.Compare
                return Result<User>.Fail(Constants.Messages.LoginFailed, "INVALID_CREDENTIALS");

            // Ghi audit log đăng nhập
            await _auditService.LogAsync(user.UserId, "Login", "User", user.UserId, "Đăng nhập thành công");

            return Result<User>.Success(user, Constants.Messages.LoginSuccess);
        }

        public async Task<Result> LogoutAsync(int userId)
        {
            await _auditService.LogAsync(userId, "Logout", "User", userId, "Đăng xuất");
            return Result.Success("Đăng xuất thành công");
        }

        public async Task<Result<bool>> HasPermissionAsync(int userId, string permission)
        {
            var user = await _unitOfWork.Users.GetUserWithRoleAsync(userId);
            if (user == null) return Result<bool>.Fail("Người dùng không tồn tại");

            // Ví dụ phân quyền dựa trên Role (có thể mở rộng thành Permission table)
            bool hasPermission = user.Role.RoleName switch
            {
                "Admin" => true,
                "Doctor" => permission is "CanCreateExamination" or "ViewReports",
                "Receptionist" => permission is "ManagePatients" or "CanCreateExamination",
                "Pharmacist" => permission is "CanManageMedicine",
                _ => false
            };

            return Result<bool>.Success(hasPermission);
        }

        public async Task<Result<List<string>>> GetUserPermissionsAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetUserWithRoleAsync(userId);
            if (user == null) return Result<List<string>>.Fail("Người dùng không tồn tại");

            var permissions = user.Role.RoleName switch
            {
                "Admin" => new List<string> { "ManagePatients", "ManageDoctors", "CanCreateExamination", "CanManageMedicine", "ViewReports", "ManageUsers", "ManageRoles" },
                "Doctor" => new List<string> { "CanCreateExamination", "ViewReports" },
                "Receptionist" => new List<string> { "ManagePatients", "CanCreateExamination" },
                "Pharmacist" => new List<string> { "CanManageMedicine" },
                _ => new List<string>()
            };

            return Result<List<string>>.Success(permissions);
        }

        #endregion

        #region User Management

        public async Task<Result<User>> CreateUserAsync(User user, string plainPassword, int currentUserId)
        {
            try
            {
                // Chỉ Admin mới tạo user
                var currentUser = await _unitOfWork.Users.GetByIdAsync(currentUserId);
                if (currentUser?.Role.RoleName != "Admin")
                    return Result<User>.Fail(Constants.Messages.Unauthorized);

                // Kiểm tra trùng username/email
                if (await _unitOfWork.Users.IsUsernameExistAsync(user.Username))
                    return Result<User>.Fail("Tên đăng nhập đã tồn tại.", "DUPLICATE_USERNAME");

                if (!string.IsNullOrEmpty(user.Email) && await _unitOfWork.Users.IsEmailExistAsync(user.Email))
                    return Result<User>.Fail("Email đã được sử dụng.", "DUPLICATE_EMAIL");

                // Hash mật khẩu (trong thực tế dùng BCrypt)
                user.Password = HashPassword(plainPassword);
                user.CreatedAt = DateTime.Now;
                user.IsActive = true;

                var createdUser = await _unitOfWork.Users.AddAsync(user);

                await _auditService.LogAsync(currentUserId, "CreateUser", "User", createdUser.UserId,
                    $"Tạo tài khoản mới: {user.Username} - {user.FullName} - Vai trò: {user.Role.RoleName}");

                var fullUser = await _unitOfWork.Users.GetUserWithRoleAsync(createdUser.UserId);
                return Result<User>.Success(fullUser!, "Tạo tài khoản thành công!");
            }
            catch (Exception ex)
            {
                return Result<User>.Fail($"Lỗi tạo tài khoản: {ex.Message}");
            }
        }

        public async Task<Result<User>> UpdateUserAsync(int userId, User user, int currentUserId)
        {
            try
            {
                var currentUser = await _unitOfWork.Users.GetByIdAsync(currentUserId);
                if (currentUser?.Role.RoleName != "Admin" && currentUserId != userId)
                    return Result<User>.Fail(Constants.Messages.Unauthorized);

                var existing = await _unitOfWork.Users.GetByIdAsync(userId);
                if (existing == null) return Result<User>.Fail(Constants.Messages.DataNotFound);

                // Không cho sửa username và password ở đây
                user.Username = existing.Username;
                user.Password    = existing.Password;
                user.UserId = userId;

                await _unitOfWork.Users.UpdateAsync(user);

                await _auditService.LogAsync(currentUserId, "UpdateUser", "User", userId,
                    $"Cập nhật thông tin người dùng: {user.FullName}");

                return Result<User>.Success(user, Constants.Messages.SaveSuccess);
            }
            catch (Exception ex)
            {
                return Result<User>.Fail($"Lỗi cập nhật: {ex.Message}");
            }
        }

        public async Task<Result> ChangePasswordAsync(int userId, string oldPasswordHash, string newPasswordHash, int currentUserId)
        {
            try
            {
                if (userId != currentUserId)
                    return Result.Fail(Constants.Messages.Unauthorized);

                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user == null) return Result.Fail(Constants.Messages.DataNotFound);

                if (user.Password != oldPasswordHash)
                    return Result.Fail("Mật khẩu cũ không đúng.", "INVALID_OLD_PASSWORD");

                user.Password = newPasswordHash;
                user.UpdatedAt = DateTime.Now;

                await _unitOfWork.Users.UpdateAsync(user);

                await _auditService.LogAsync(currentUserId, "ChangePassword", "User", userId, "Đổi mật khẩu thành công");

                return Result.Success("Đổi mật khẩu thành công!");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Lỗi đổi mật khẩu: {ex.Message}");
            }
        }

        public async Task<Result> ToggleUserActiveAsync(int userId, bool isActive, int currentUserId)
        {
            try
            {
                var admin = await _unitOfWork.Users.GetByIdAsync(currentUserId);
                if (admin?.Role.RoleName != "Admin")
                    return Result.Fail(Constants.Messages.Unauthorized);

                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user == null) return Result.Fail(Constants.Messages.DataNotFound);

                user.IsActive = isActive;
                user.UpdatedAt = DateTime.Now;

                await _unitOfWork.Users.UpdateAsync(user);

                await _auditService.LogAsync(currentUserId, isActive ? "ActivateUser" : "DeactivateUser", "User", userId,
                    $"{(isActive ? "Mở khóa" : "Khóa")} tài khoản: {user.Username}");

                return Result.Success(isActive ? "Mở khóa tài khoản thành công" : "Khóa tài khoản thành công");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Lỗi thay đổi trạng thái: {ex.Message}");
            }
        }

        public async Task<Result> DeleteUserAsync(int userId, int currentUserId)
        {
            try
            {
                var admin = await _unitOfWork.Users.GetByIdAsync(currentUserId);
                if (admin?.Role.RoleName != "Admin")
                    return Result.Fail(Constants.Messages.Unauthorized);

                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user == null) return Result.Fail(Constants.Messages.DataNotFound);

                // Soft delete
                user.IsActive = false;
                await _unitOfWork.Users.UpdateAsync(user);

                await _auditService.LogAsync(currentUserId, "DeleteUser", "User", userId,
                    $"Xóa (ẩn) tài khoản: {user.Username}");

                return Result.Success("Xóa tài khoản thành công (soft delete)");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Lỗi xóa tài khoản: {ex.Message}");
            }
        }

        #endregion

        #region Query Operations

        public async Task<Result<User>> GetUserWithDetailsAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetUserWithFullAuditAsync(userId);
            return user != null
                ? Result<User>.Success(user)
                : Result<User>.Fail(Constants.Messages.DataNotFound);
        }

        public async Task<PagedResult<IEnumerable<User>>> GetUsersPagedAsync(
            int pageIndex, int pageSize, string? searchKeyword, int? roleId, bool? isActive,
            Expression<Func<User, object>>? orderBy, bool ascending, bool includeRole)
        {
            var (users, total) = await _unitOfWork.Users.GetUsersPagedAsync(
                pageIndex, pageSize, searchKeyword, roleId, isActive, orderBy, ascending, includeRole);

            return PagedResult<IEnumerable<User>>.Success(users, total, pageIndex, pageSize);
        }

        public async Task<Result<IEnumerable<User>>> SearchUsersAsync(string keyword, int limit = 10)
        {
            var users = await _unitOfWork.Users.AdvancedSearchAsync(keyword: keyword);
            return Result<IEnumerable<User>>.Success(users.Take(limit));
        }

        public async Task<Result<User>> GetUserByUsernameAsync(string username)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(username);
            return user != null
                ? Result<User>.Success(user)
                : Result<User>.Fail("Không tìm thấy người dùng.", "USER_NOT_FOUND");
        }

        public async Task<Result<IEnumerable<User>>> GetUsersByRoleAsync(int roleId)
        {
            var users = await _unitOfWork.Users.GetUsersByRoleAsync(roleId);
            return Result<IEnumerable<User>>.Success(users);
        }

        #endregion

        #region Audit & Activity

        public async Task<PagedResult<IEnumerable<AuditLog>>> GetUserAuditLogsAsync(
            int userId, int pageIndex, int pageSize, DateTime? fromDate, DateTime? toDate, string? action)
        {
            var logs = await _unitOfWork.Users.GetUserAuditLogsAsync(userId, fromDate, toDate, action);
            var total = logs.Count();
            var paged = logs.Skip((pageIndex - 1) * pageSize).Take(pageSize);

            return PagedResult<IEnumerable<AuditLog>>.Success(paged, total, pageIndex, pageSize);
        }

        public async Task<Result<IEnumerable<(User User, int ActionCount)>>> GetTopActiveUsersAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            var topUsers = await _unitOfWork.Users.GetTopActiveUsersAsync(fromDate, toDate, topCount);
            return Result<IEnumerable<(User, int)>>.Success(topUsers);
        }

        #endregion

        #region Statistics

        public async Task<Result<Dictionary<string, int>>> GetUserCountByRoleAsync()
            => Result<Dictionary<string, int>>.Success(await _unitOfWork.Users.GetUserCountByRoleAsync());

        public async Task<Result<Dictionary<DateTime, int>>> GetLoginStatsByPeriodAsync(
            DateTime fromDate, DateTime toDate, string groupBy = "day")
        {
            // Giả sử audit log có Action = "Login"
            var logs = await _unitOfWork.AuditLogs.Query()
                .Where(l => l.Action == "Login" &&
                            l.Timestamp.Date >= fromDate.Date &&
                            l.Timestamp.Date <= toDate.Date)
                .ToListAsync();

            var stats = groupBy.ToLower() switch
            {
                "day" => logs.GroupBy(l => l.Timestamp.Date)
                             .ToDictionary(g => g.Key, g => g.Count()),
                "month" => logs.GroupBy(l => new DateTime(l.Timestamp.Year, l.Timestamp.Month, 1))
                               .ToDictionary(g => g.Key, g => g.Count()),
                _ => logs.GroupBy(l => l.Timestamp.Date)
                         .ToDictionary(g => g.Key, g => g.Count())
            };

            return Result<Dictionary<DateTime, int>>.Success(stats);
        }

        #region User Management với DTOs

        public async Task<Result<UserDetailDto>> CreateUserFromDtoAsync(UserCreateDto dto, string plainPassword, int currentUserId)
        {
            var user = dto.ToEntity();
            var result = await CreateUserAsync(user, plainPassword, currentUserId);

            if (!result.IsSuccess)
                return Result<UserDetailDto>.Fail(result.Message, result.ErrorCode);

            return Result<UserDetailDto>.Success(result.Data!.ToUserDetailDto(), "Tạo người dùng thành công!");
        }

        public async Task<Result<UserDetailDto>> UpdateUserFromDtoAsync(int userId, UserUpdateDto dto, int currentUserId)
        {
            var user = dto.ToEntity();
            var result = await UpdateUserAsync(userId, user, currentUserId);

            if (!result.IsSuccess)
                return Result<UserDetailDto>.Fail(result.Message, result.ErrorCode);

            return Result<UserDetailDto>.Success(result.Data!.ToUserDetailDto(), "Cập nhật người dùng thành công!");
        }

        #endregion

        #region Query Operations với DTOs

        public async Task<PagedResult<IEnumerable<UserListDto>>> GetUsersPagedWithDtoAsync(
            int pageIndex, int pageSize, string? searchKeyword, int? roleId, bool? isActive,
            Expression<Func<User, object>>? orderBy, bool ascending, bool includeRole)
        {
            var result = await GetUsersPagedAsync(
                pageIndex, pageSize, searchKeyword, roleId, isActive, orderBy, ascending, includeRole);

            if (!result.IsSuccess)
                return (PagedResult<IEnumerable<UserListDto>>)PagedResult<IEnumerable<UserListDto>>.Fail(result.Message, result.ErrorCode);

            var users = result.Data!;
            var userDtos = users.ToUserListDtos();

            return PagedResult<IEnumerable<UserListDto>>.Success(
                userDtos, result.TotalCount, pageIndex, pageSize);
        }

        public async Task<Result<UserDetailDto>> GetUserWithDetailsDtoAsync(int userId)
        {
            var result = await GetUserWithDetailsAsync(userId);

            if (!result.IsSuccess)
                return Result<UserDetailDto>.Fail(result.Message, result.ErrorCode);

            return Result<UserDetailDto>.Success(result.Data!.ToUserDetailDto());
        }
        #endregion

        #endregion

        // Helper: Hash mật khẩu đơn giản (thực tế dùng BCrypt)
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public Task<Result<User>> CreateUserAsync(UserCreateDto user, string plainPassword, int currentUserId)
        {
            throw new NotImplementedException();
        }
    }

}
