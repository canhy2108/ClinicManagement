using ClinicManagement.Entities;
using ClinicManagement.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagement.Data.Repositories
{
    public class MedicineTransactionRepository : Repository<MedicineTransaction>, IMedicineTransactionRepository
    {
        public MedicineTransactionRepository(ClinicDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<MedicineTransaction>> GetByMedicineIdAsync(int medicineId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.MedicineTransactions
                .Where(t => t.MedicineId == medicineId)
                .Include(t => t.Medicine)
                .Include(t => t.PerformedBy)
                .Include(t => t.RelatedExamination);

            if (fromDate.HasValue)
                query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<MedicineTransaction, Examination?>)query.Where(t => t.TransactionDate >= fromDate.Value);
            if (toDate.HasValue)
                query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<MedicineTransaction, Examination?>)query.Where(t => t.TransactionDate <= toDate.Value);

            return await query.OrderByDescending(t => t.TransactionDate).ToListAsync();
        }

        public async Task<IEnumerable<MedicineTransaction>> GetByTypeAsync(string transactionType)
        {
            return await _context.MedicineTransactions
                .Where(t => t.TransactionType == transactionType.Trim())
                .Include(t => t.Medicine)
                .Include(t => t.PerformedBy)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }



        public async Task<IEnumerable<MedicineTransaction>> GetByExaminationIdAsync(int examinationId)
        {
            return await _context.MedicineTransactions
                .Where(t => t.RelatedExaminationId == examinationId)
                .Include(t => t.Medicine)
                .Include(t => t.RelatedExamination)
                .ThenInclude(e => e!.Patient)
                .Include(t => t.RelatedExamination)
                .ThenInclude(e => e!.Doctor)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MedicineTransaction>> GetByUserIdAsync(int userId)
        {
            return await _context.MedicineTransactions
                .Where(t => t.PerformedByUserId == userId)
                .Include(t => t.Medicine)
                .Include(t => t.PerformedBy)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        public async Task<(int TotalImport, int TotalExport, int NetChange)> GetStockMovementSummaryAsync(DateTime fromDate, DateTime toDate)
        {
            var transactions = await _context.MedicineTransactions
                .Where(t => t.TransactionDate.Date >= fromDate.Date && t.TransactionDate.Date <= toDate.Date)
                .ToListAsync();

            int importQty = transactions.Where(t => t.TransactionType == "Import").Sum(t => t.Quantity);
            int exportQty = transactions.Where(t => t.TransactionType == "Export").Sum(t => Math.Abs(t.Quantity));
            int netChange = transactions.Sum(t => t.Quantity);

            return (importQty, exportQty, netChange);
        }

        public async Task<(IEnumerable<MedicineTransaction> Transactions, int TotalCount)> GetTransactionsPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            int? medicineId = null,
            string? transactionType = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            Expression<Func<MedicineTransaction, object>>? orderBy = null,
            bool ascending = false)
        {
            var query = _context.MedicineTransactions.AsQueryable();

            // Apply filters
            if (medicineId.HasValue)
                query = query.Where(t => t.MedicineId == medicineId.Value);

            if (!string.IsNullOrWhiteSpace(transactionType))
                query = query.Where(t => t.TransactionType == transactionType.Trim());

            if (fromDate.HasValue)
                query = query.Where(t => t.TransactionDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(t => t.TransactionDate <= toDate.Value);

            // Count total
            var totalCount = await query.CountAsync();

            // Apply ordering
            if (orderBy != null)
            {
                query = ascending ? query.OrderBy(orderBy) : query.OrderByDescending(orderBy);
            }
            else
            {
                query = query.OrderByDescending(t => t.TransactionDate);
            }

            // Apply includes
            query = query
                .Include(t => t.Medicine)
                .Include(t => t.PerformedBy)
                .Include(t => t.RelatedExamination);

            // Apply paging
            var transactions = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (transactions, totalCount);
        }
    }
}