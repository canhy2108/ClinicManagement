// ClinicManagement.Business/Interfaces/IRoleService.cs
using ClinicManagement.Business.Common;
using ClinicManagement.Entities;
using System.Linq.Expressions;

namespace ClinicManagement.Business.Interfaces
{
    public interface IRoleService
    {
        #region CRUD Operations for Role

        /// <summary>
        /// Tạo vai trò mới với danh sách quyền
        /// </summary>
        Task<Result<Role>> CreateRoleAsync(Role role, List<string> permissions, int currentUserId);

        /// <summary>
        /// Cập nhật vai trò (tên, mô tả, quyền)
        /// </summary>
        Task<Result<Role>> UpdateRoleAsync(int roleId, Role role, List<string> permissions, int currentUserId);

        /// <summary>
        /// Xóa vai trò (chỉ nếu không có người dùng nào đang sử dụng)
        /// </summary>
        Task<Result> DeleteRoleAsync(int roleId, int currentUserId);

        #endregion

        #region Query Operations

        /// <summary>
        /// Lấy vai trò kèm danh sách quyền chi tiết
        /// </summary>
        Task<Result<Role>> GetRoleWithPermissionsAsync(int roleId);

        /// <summary>
        /// Lấy tất cả vai trò kèm quyền và số lượng người dùng
        /// </summary>
        Task<Result<IEnumerable<Role>>> GetAllRolesWithDetailsAsync();

        /// <summary>
        /// Lấy danh sách vai trò phân trang
        /// </summary>
        Task<PagedResult<IEnumerable<Role>>> GetRolesPagedAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            string? searchKeyword = null,
            Expression<Func<Role, object>>? orderBy = null,
            bool ascending = true);

        /// <summary>
        /// Lấy danh sách tất cả quyền có thể gán (danh sách enum Permission hoặc từ DB)
        /// </summary>
        Task<Result<List<string>>> GetAllAvailablePermissionsAsync();

        #endregion

        #region Permission Management

        /// <summary>
        /// Gán hoặc cập nhật quyền cho một vai trò
        /// </summary>
        Task<Result> AssignPermissionsToRoleAsync(int roleId, List<string> permissions, int currentUserId);

        /// <summary>
        /// Lấy danh sách quyền của một vai trò
        /// </summary>
        Task<Result<List<string>>> GetRolePermissionsAsync(int roleId);

        /// <summary>
        /// Kiểm tra vai trò có quyền cụ thể không
        /// </summary>
        Task<Result<bool>> RoleHasPermissionAsync(int roleId, string permission);

        #endregion

        #region Statistics & Validation

        /// <summary>
        /// Thống kê số lượng người dùng theo từng vai trò
        /// </summary>
        Task<Result<Dictionary<string, int>>> GetUserCountByRoleAsync();

        /// <summary>
        /// Kiểm tra vai trò có đang được sử dụng không (có người dùng gán)
        /// </summary>
        Task<Result<bool>> IsRoleInUseAsync(int roleId);

        #endregion
    }
}