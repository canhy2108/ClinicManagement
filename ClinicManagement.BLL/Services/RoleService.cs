// ClinicManagement.Business/Services/RoleService.cs
using System.Linq.Expressions;
using System.Text.Json;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.UnitOfWork;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Business.Services
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;

        public RoleService(IUnitOfWork unitOfWork, IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
        }

        // Danh sách quyền hợp lệ (có thể mở rộng thành bảng Permission riêng)
        private readonly List<string> _availablePermissions = new()
        {
            "ManagePatients",
            "ManageDoctors",
            "CanCreateExamination",
            "CanManageMedicine",
            "ViewReports",
            "ManageUsers",
            "ManageRoles"
        };

        public async Task<Result<Role>> CreateRoleAsync(Role role, List<string> permissions, int currentUserId)
        {
            try
            {
                // Chỉ Admin mới được tạo/sửa vai trò
                var currentUser = await _unitOfWork.Users.GetByIdAsync(currentUserId);
                if (currentUser?.Role.RoleName != "Admin")
                    return Result<Role>.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                // Validation
                if (string.IsNullOrWhiteSpace(role.RoleName))
                    return Result<Role>.Fail("Tên vai trò không được để trống.", "VALIDATION_ERROR");

                var existing = await _unitOfWork.Roles.Query()
                    .FirstOrDefaultAsync(r => r.RoleName.ToLower() == role.RoleName.Trim().ToLower());
                if (existing != null)
                    return Result<Role>.Fail("Tên vai trò đã tồn tại.", "DUPLICATE_ROLE_NAME");

                // Kiểm tra quyền hợp lệ
                var invalidPermissions = permissions.Except(_availablePermissions).ToList();
                if (invalidPermissions.Any())
                    return Result<Role>.Fail($"Các quyền không hợp lệ: {string.Join(", ", invalidPermissions)}", "INVALID_PERMISSIONS");

                await _unitOfWork.BeginTransactionAsync();

                var createdRole = await _unitOfWork.Roles.AddAsync(role);

                // Gán quyền (ở đây lưu dưới dạng chuỗi JSON trong Description hoặc mở rộng bảng RolePermission)
                // Cách đơn giản: lưu vào Description dưới dạng JSON
                role.Description = System.Text.Json.JsonSerializer.Serialize(permissions);

                await _unitOfWork.Roles.UpdateAsync(role);

                await _auditService.LogAsync(currentUserId, "CreateRole", "Role", createdRole.RoleId,
                    $"Tạo vai trò mới: {role.RoleName} với {permissions.Count} quyền");

                await _unitOfWork.CommitTransactionAsync();

                var fullRole = await GetRoleWithPermissionsAsync(createdRole.RoleId);
                return fullRole;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<Role>.Fail($"Lỗi tạo vai trò: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<Role>> UpdateRoleAsync(int roleId, Role role, List<string> permissions, int currentUserId)
        {
            try
            {
                var currentUser = await _unitOfWork.Users.GetByIdAsync(currentUserId);
                if (currentUser?.Role.RoleName != "Admin")
                    return Result<Role>.Fail(Constants.Messages.Unauthorized);

                var existing = await _unitOfWork.Roles.GetByIdAsync(roleId);
                if (existing == null)
                    return Result<Role>.Fail(Constants.Messages.DataNotFound, "ROLE_NOT_FOUND");

                // Kiểm tra trùng tên (trừ chính nó)
                var nameConflict = await _unitOfWork.Roles.Query()
                    .FirstOrDefaultAsync(r => r.RoleName.ToLower() == role.RoleName.Trim().ToLower() && r.RoleId != roleId);
                if (nameConflict != null)
                    return Result<Role>.Fail("Tên vai trò đã tồn tại.", "DUPLICATE_ROLE_NAME");

                // Kiểm tra quyền hợp lệ
                var invalidPermissions = permissions.Except(_availablePermissions).ToList();
                if (invalidPermissions.Any())
                    return Result<Role>.Fail($"Các quyền không hợp lệ: {string.Join(", ", invalidPermissions)}");

                existing.RoleName = role.RoleName.Trim();
                existing.Description = System.Text.Json.JsonSerializer.Serialize(permissions);

                await _unitOfWork.Roles.UpdateAsync(existing);

                await _auditService.LogAsync(currentUserId, "UpdateRole", "Role", roleId,
                    $"Cập nhật vai trò: {existing.RoleName} - Quyền mới: {permissions.Count} quyền");

                var updated = await GetRoleWithPermissionsAsync(roleId);
                return updated;
            }
            catch (Exception ex)
            {
                return Result<Role>.Fail($"Lỗi cập nhật vai trò: {ex.Message}");
            }
        }

        public async Task<Result> DeleteRoleAsync(int roleId, int currentUserId)
        {
            try
            {
                var currentUser = await _unitOfWork.Users.GetByIdAsync(currentUserId);
                if (currentUser?.Role.RoleName != "Admin")
                    return Result.Fail(Constants.Messages.Unauthorized);

                var role = await _unitOfWork.Roles.GetByIdAsync(roleId);
                if (role == null) return Result.Fail(Constants.Messages.DataNotFound);

                var inUse = await _unitOfWork.Users.Query().AnyAsync(u => u.RoleId == roleId);
                if (inUse)
                    return Result.Fail("Không thể xóa vai trò đang có người dùng sử dụng.", "ROLE_IN_USE");

                await _unitOfWork.Roles.DeleteAsync(roleId);

                await _auditService.LogAsync(currentUserId, "DeleteRole", "Role", roleId,
                    $"Xóa vai trò: {role.RoleName}");

                return Result.Success("Xóa vai trò thành công!");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Lỗi xóa vai trò: {ex.Message}");
            }
        }

        public async Task<Result<Role>> GetRoleWithPermissionsAsync(int roleId)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(roleId);
            if (role == null) return Result<Role>.Fail(Constants.Messages.DataNotFound);

            

            // Tạo DTO hoặc mở rộng Role để có Permissions property nếu cần
            // Ở đây trả về Role gốc + log
            return Result<Role>.Success(role, $"Vai trò {role.RoleName}");
        }

        public async Task<Result<IEnumerable<Role>>> GetAllRolesWithDetailsAsync()
        {
            var roles = await _unitOfWork.Roles.GetAllAsync();
            return Result<IEnumerable<Role>>.Success(roles);
        }

        public async Task<PagedResult<IEnumerable<Role>>> GetRolesPagedAsync(
            int pageIndex, int pageSize, string? searchKeyword, Expression<Func<Role, object>>? orderBy, bool ascending)
        {
            Expression<Func<Role, bool>>? predicate = null;
            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                searchKeyword = searchKeyword.Trim().ToLower();
                predicate = r => r.RoleName.ToLower().Contains(searchKeyword);
            }

            Func<IQueryable<Role>, IOrderedQueryable<Role>> orderFunc;

            if (orderBy != null)
            {
                if (ascending)
                    orderFunc = q => q.OrderBy(orderBy);
                else
                    orderFunc = q => q.OrderByDescending(orderBy);
            }
            else
            {
                if (ascending)
                    orderFunc = q => q.OrderBy(r => r.RoleName);
                else
                    orderFunc = q => q.OrderByDescending(r => r.RoleName);
            }

            var (roles, total) = await _unitOfWork.Roles.FindWithPagingAsync(
                predicate: predicate,
                orderBy: orderFunc,
                pageIndex: pageIndex,
                pageSize: pageSize);

            return PagedResult<IEnumerable<Role>>.Success(roles, total, pageIndex, pageSize);
        }

        public Task<Result<List<string>>> GetAllAvailablePermissionsAsync()
        {
            return Task.FromResult(Result<List<string>>.Success(_availablePermissions));
        }

        public async Task<Result> AssignPermissionsToRoleAsync(int roleId, List<string> permissions, int currentUserId)
        {
            var updateResult = await UpdateRoleAsync(roleId, new Role { RoleName = "" }, permissions, currentUserId);
            return updateResult.IsSuccess
                ? Result.Success("Gán quyền thành công!")
                : Result.Fail(updateResult.Message);
        }

        public async Task<Result<List<string>>> GetRolePermissionsAsync(int roleId)
        {
            var roleResult = await _unitOfWork.Roles.GetByIdAsync(roleId);
            if (roleResult == null)
                return Result<List<string>>.Fail("Không tìm thấy vai trò.");

            var description = roleResult.Description ?? string.Empty;

            if (string.IsNullOrWhiteSpace(description) ||
                !description.TrimStart().StartsWith("["))
            {
                return Result<List<string>>.Success(new List<string>());
            }

            try
            {
                var permissions = System.Text.Json.JsonSerializer.Deserialize<List<string>>(description);
                return Result<List<string>>.Success(permissions ?? new List<string>());
            }
            catch (JsonException)
            {
                return Result<List<string>>.Success(new List<string>());
            }
        }

        public async Task<Result<bool>> RoleHasPermissionAsync(int roleId, string permission)
        {
            var permsResult = await GetRolePermissionsAsync(roleId);
            if (!permsResult.IsSuccess) return Result<bool>.Fail(permsResult.Message);

            return Result<bool>.Success(permsResult.Data!.Contains(permission));
        }

        public async Task<Result<Dictionary<string, int>>> GetUserCountByRoleAsync()
        {
            var stats = await _unitOfWork.Users.GetUserCountByRoleAsync();
            return Result<Dictionary<string, int>>.Success(stats);
        }

        public async Task<Result<bool>> IsRoleInUseAsync(int roleId)
        {
            var inUse = await _unitOfWork.Users.Query().AnyAsync(u => u.RoleId == roleId);
            return Result<bool>.Success(inUse);
        }
    }
}