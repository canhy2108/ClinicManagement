using System.Drawing;
using System.Linq.Expressions;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.UnitOfWork;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace ClinicManagement.Business.Services
{
    public class AuditService : IAuditService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuditService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public async Task<Result> LogAsync(
            int userId,
            string action,
            string entityName,
            int? entityId = null,
            string? description = null,
            string? ipAddress = null,
            string? userAgent = null)
        {
            try
            {
                var log = new AuditLog
                {
                    UserId = userId,
                    Action = action.Trim().ToUpper(),
                    EntityName = entityName.Trim(),
                    EntityId = entityId,
                    Description = description?.Trim() ?? string.Empty,
                    Timestamp = DateTime.Now,
                    IpAddress = ipAddress?.Trim(),
                    UserAgent = userAgent?.Trim()
                };

                await _unitOfWork.AuditLogs.AddAsync(log);
                return Result.Success("Ghi audit log thành công");
            }
            catch (Exception ex)
            {
                // Không throw vì audit không được làm hỏng nghiệp vụ chính
                // Có thể ghi vào file log hệ thống nếu cần
                return Result.Fail($"Lỗi ghi audit log: {ex.Message}");
            }
        }

        public async Task<Result> LogSystemAsync(
            string action,
            string? entityName = null,
            int? entityId = null,
            string? description = null,
            Exception? exception = null)
        {
            try
            {
                var log = new AuditLog
                {
                    UserId = 0, // System = 0
                    Action = $"SYSTEM_{action.Trim().ToUpper()}",
                    EntityName = entityName ?? "System",
                    EntityId = entityId,
                    Description = $"{description ?? string.Empty} {(exception != null ? $"Exception: {exception.Message}" : "")}".Trim(),
                    Timestamp = DateTime.Now
                };

                await _unitOfWork.AuditLogs.AddAsync(log);
                return Result.Success();
            }
            catch
            {
                return Result.Fail("Lỗi ghi system log");
            }
        }

        public async Task<PagedResult<IEnumerable<AuditLog>>> GetAuditLogsPagedAsync(
    int pageIndex, int pageSize, int? userId, string? action, string? entityName,
    DateTime? fromDate, DateTime? toDate, Expression<Func<AuditLog, object>>? orderBy, bool ascending)
        {
            Expression<Func<AuditLog, bool>>? predicate = null;

            if (userId.HasValue || !string.IsNullOrWhiteSpace(action) || !string.IsNullOrWhiteSpace(entityName) ||
                fromDate.HasValue || toDate.HasValue)
            {
                predicate = l =>
                    (!userId.HasValue || l.UserId == userId.Value) &&
                    (string.IsNullOrWhiteSpace(action) || l.Action.Contains(action.Trim().ToUpper())) &&
                    (string.IsNullOrWhiteSpace(entityName) || l.EntityName.Contains(entityName.Trim())) &&
                    (!fromDate.HasValue || l.Timestamp.Date >= fromDate.Value.Date) &&
                    (!toDate.HasValue || l.Timestamp.Date <= toDate.Value.Date);
            }

            // === SỬA ĐOẠN NÀY - Tách riêng để tránh lỗi kiểu Expression ===
            Func<IQueryable<AuditLog>, IOrderedQueryable<AuditLog>> orderFunc;

            if (orderBy != null)
            {
                orderFunc = ascending
                    ? q => q.OrderBy(orderBy)
                    : q => q.OrderByDescending(orderBy);
            }
            else
            {
                // Mặc định sắp xếp theo thời gian giảm dần
                orderFunc = q => q.OrderByDescending(l => l.Timestamp);
            }
            // ================================================

            var (logs, total) = await _unitOfWork.AuditLogs.FindWithPagingAsync(
                predicate: predicate,
                orderBy: orderFunc,
                pageIndex: pageIndex,
                pageSize: pageSize,
                tracking: false,
                includes: l => l.User!);

            return PagedResult<IEnumerable<AuditLog>>.Success(logs, total, pageIndex, pageSize);
        }

        public async Task<Result<AuditLog>> GetAuditLogByIdAsync(int logId)
        {
            var log = await _unitOfWork.AuditLogs.FirstOrDefaultAsync(l => l.LogId == logId, l => l.User!);
            return log != null
                ? Result<AuditLog>.Success(log)
                : Result<AuditLog>.Fail("Không tìm thấy bản ghi audit.");
        }

        public async Task<Result<Dictionary<DateTime, int>>> GetActivityStatsByPeriodAsync(
            DateTime fromDate, DateTime toDate, string groupBy = "day")
        {
            var query = _unitOfWork.AuditLogs.Query()
                .Where(l => l.Timestamp.Date >= fromDate.Date && l.Timestamp.Date <= toDate.Date);

            var stats = groupBy.ToLower() switch
            {
                "day" => await query.GroupBy(l => l.Timestamp.Date)
                                   .Select(g => new { Date = g.Key, Count = g.Count() })
                                   .OrderBy(x => x.Date)
                                   .ToDictionaryAsync(k => k.Date, v => v.Count),

                "month" => await query.GroupBy(l => new { l.Timestamp.Year, l.Timestamp.Month })
                                     .Select(g => new { Date = new DateTime(g.Key.Year, g.Key.Month, 1), Count = g.Count() })
                                     .OrderBy(x => x.Date)
                                     .ToDictionaryAsync(k => k.Date, v => v.Count),

                _ => await query.GroupBy(l => l.Timestamp.Date)
                               .Select(g => new { Date = g.Key, Count = g.Count() })
                               .ToDictionaryAsync(k => k.Date, v => v.Count)
            };

            return Result<Dictionary<DateTime, int>>.Success(stats);
        }

        public async Task<Result<IEnumerable<(string Action, int Count)>>> GetTopActionsAsync(
            DateTime? fromDate = null, DateTime? toDate = null, int topCount = 10)
        {
            var query = _unitOfWork.AuditLogs.Query();

            if (fromDate.HasValue)
                query = query.Where(l => l.Timestamp.Date >= fromDate.Value.Date);
            if (toDate.HasValue)
                query = query.Where(l => l.Timestamp.Date <= toDate.Value.Date);

            var topActionsTemp = await query
                .GroupBy(l => l.Action)
                .Select(g => new { Action = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(topCount)
                .ToListAsync(); 

            var topActions = topActionsTemp.Select(x => (Action: x.Action, Count: x.Count));

            return Result<IEnumerable<(string Action, int Count)>>.Success(topActions);
        }

        public async Task<Result<IEnumerable<(User User, int ActionCount)>>> GetTopActiveUsersAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            var topUsers = await _unitOfWork.AuditLogs.Query()
                .Where(l => l.Timestamp.Date >= fromDate.Date && l.Timestamp.Date <= toDate.Date)
                .GroupBy(l => l.User)
                .Select(g => new { User = g.Key!, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(topCount)
                .ToListAsync();

            var result = topUsers.Select(x => (x.User, x.Count));
            return Result<IEnumerable<(User, int)>>.Success(result);
        }

        public async Task<Result<byte[]>> ExportAuditLogExcelAsync(
            DateTime fromDate,
    DateTime toDate,
    int? userId = null,
    string? action = null)
        {
            // Sửa: Thêm entityName = null để đủ tham số
            var logsResult = await GetAuditLogsPagedAsync(
                pageIndex: 1,
                pageSize: 10000, // Lấy nhiều nhất có thể
                userId: userId,
                action: action,
                entityName: null,        // ← THÊM DÒNG NÀY
                fromDate: fromDate,
                toDate: toDate,
                orderBy: null,
                ascending: false);

            if (!logsResult.IsSuccess || logsResult.Data == null || !logsResult.Data.Any())
                return Result<byte[]>.Fail("Không có dữ liệu để xuất.");

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Audit Log");

            // Header
            ws.Cells[1, 1].Value = "Thời gian";
            ws.Cells[1, 2].Value = "Người dùng";
            ws.Cells[1, 3].Value = "Hành động";
            ws.Cells[1, 4].Value = "Thực thể";
            ws.Cells[1, 5].Value = "ID thực thể";
            ws.Cells[1, 6].Value = "Mô tả";
            ws.Cells[1, 7].Value = "IP";

            ws.Cells[1, 1, 1, 7].Style.Font.Bold = true;
            ws.Cells[1, 1, 1, 7].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[1, 1, 1, 7].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

            int row = 2;
            foreach (var log in logsResult.Data!)
            {
                ws.Cells[row, 1].Value = log.Timestamp.ToString("dd/MM/yyyy HH:mm:ss");
                ws.Cells[row, 2].Value = log.User?.FullName ?? "System";
                ws.Cells[row, 3].Value = log.Action;
                ws.Cells[row, 4].Value = log.EntityName;
                ws.Cells[row, 5].Value = log.EntityId;
                ws.Cells[row, 6].Value = log.Description;
                ws.Cells[row, 7].Value = log.IpAddress;

                row++;
            }

            ws.Cells.AutoFitColumns();

            var bytes = await package.GetAsByteArrayAsync();
            return Result<byte[]>.Success(bytes, $"AuditLog_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.xlsx");
        }
    }
}