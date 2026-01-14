using ClinicManagement.Entities;
using System.Linq.Expressions;

namespace ClinicManagement.Data.Interfaces
{
    public interface IMedicineTransactionRepository : IRepository<MedicineTransaction>
    {
        /// <summary>
        /// Lấy lịch sử giao dịch của một thuốc trong khoảng thời gian
        /// </summary>
        Task<IEnumerable<MedicineTransaction>> GetByMedicineIdAsync(
            int medicineId,
            DateTime? fromDate = null,
            DateTime? toDate = null);

        /// <summary>
        /// Lấy giao dịch theo loại (Import, Export, Adjustment)
        /// </summary>
        Task<IEnumerable<MedicineTransaction>> GetByTypeAsync(string transactionType);

        /// <summary>
        /// Lấy giao dịch liên quan đến một phiếu khám (khi xuất thuốc cho bệnh nhân)
        /// </summary>
        Task<IEnumerable<MedicineTransaction>> GetByExaminationIdAsync(int examinationId);

        /// <summary>
        /// Lấy giao dịch do một người dùng thực hiện
        /// </summary>
        Task<IEnumerable<MedicineTransaction>> GetByUserIdAsync(int userId);

        /// <summary>
        /// Thống kê nhập/xuất theo khoảng thời gian
        /// </summary>
        Task<(int TotalImport, int TotalExport, int NetChange)> GetStockMovementSummaryAsync(
            DateTime fromDate,
            DateTime toDate);

        /// <summary>
        /// Lấy danh sách giao dịch phân trang + lọc
        /// </summary>
        Task<(IEnumerable<MedicineTransaction> Transactions, int TotalCount)> GetTransactionsPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            int? medicineId = null,
            string? transactionType = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            Expression<Func<MedicineTransaction, object>>? orderBy = null,
            bool ascending = false);


    }
}