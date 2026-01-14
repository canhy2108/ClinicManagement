// ClinicManagement.Business/Interfaces/IAuditService.cs
using System.Linq.Expressions;
using ClinicManagement.Business.Common;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.Interfaces
{
    public interface IAuditService
    {
        /// <summary>
        /// Ghi nhật ký hoạt động người dùng (action chính trong toàn hệ thống)
        /// </summary>
        Task<Result> LogAsync(
            int userId,
            string action,
            string entityName,
            int? entityId = null,
            string? description = null,
            string? ipAddress = null,
            string? userAgent = null);

        /// <summary>
        /// Ghi log hệ thống (lỗi, exception, background job...)
        /// </summary>
        Task<Result> LogSystemAsync(
            string action,
            string? entityName = null,
            int? entityId = null,
            string? description = null,
            Exception? exception = null);

        /// <summary>
        /// Lấy danh sách audit log phân trang + lọc nâng cao
        /// </summary>
        Task<PagedResult<IEnumerable<AuditLog>>> GetAuditLogsPagedAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            int? userId = null,
            string? action = null,
            string? entityName = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            Expression<Func<AuditLog, object>>? orderBy = null,
            bool ascending = true);

        /// <summary>
        /// Lấy chi tiết một bản ghi audit
        /// </summary>
        Task<Result<AuditLog>> GetAuditLogByIdAsync(int logId);

        /// <summary>
        /// Thống kê hoạt động người dùng theo thời gian
        /// </summary>
        Task<Result<Dictionary<DateTime, int>>> GetActivityStatsByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "day");

        /// <summary>
        /// Top hành động phổ biến nhất
        /// </summary>
        Task<Result<IEnumerable<(string Action, int Count)>>> GetTopActionsAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int topCount = 10);

        /// <summary>
        /// Top người dùng hoạt động nhiều nhất
        /// </summary>
        Task<Result<IEnumerable<(User User, int ActionCount)>>> GetTopActiveUsersAsync(
            DateTime fromDate,
            DateTime toDate,
            int topCount = 10);

        /// <summary>
        /// Xuất báo cáo audit log ra Excel
        /// </summary>
        Task<Result<byte[]>> ExportAuditLogExcelAsync(
            DateTime fromDate,
            DateTime toDate,
            int? userId = null,
            string? action = null);
    }
}