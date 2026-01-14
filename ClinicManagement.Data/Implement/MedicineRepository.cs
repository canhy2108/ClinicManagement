using ClinicManagement.Entities;
using ClinicManagement.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagement.Data.Repositories
{
    public class MedicineRepository : Repository<Medicine>, IMedicineRepository
    {
        public MedicineRepository(ClinicDbContext context) : base(context)
        {
        }

        public async Task<Medicine?> GetByMedicineCodeAsync(string medicineCode)
        {
            return await Query()
                .Include(m => m.Prescriptions)
                .Include(m => m.Transactions.OrderByDescending(t => t.TransactionDate).Take(10))
                .FirstOrDefaultAsync(m => m.MedicineCode == medicineCode.Trim().ToUpper());
        }

        public async Task<string> GenerateNewMedicineCodeAsync()
        {
            var lastMedicine = await Query()
                .OrderByDescending(m => m.MedicineCode)
                .FirstOrDefaultAsync();

            if (lastMedicine == null || string.IsNullOrEmpty(lastMedicine.MedicineCode))
                return "TH00001";

            var lastCode = lastMedicine.MedicineCode;
            if (lastCode.StartsWith("TH") && int.TryParse(lastCode.Substring(2), out int number))
            {
                return $"TH{(number + 1):00000}";
            }

            return "TH00001";
        }

        public async Task<Medicine?> GetMedicineWithRecentTransactionsAsync(int medicineId, int transactionCount = 10)
        {
            return await Query()
                .Include(m => m.Prescriptions)
                .Include(m => m.Transactions
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(transactionCount))
                .FirstOrDefaultAsync(m => m.MedicineId == medicineId);
        }

        public async Task<IEnumerable<Medicine>> AdvancedSearchAsync(
            string? keyword = null,
            string? category = null,
            string? manufacturer = null,
            string? activeIngredient = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            DateTime? expiryBefore = null)
        {
            var query = Query().Where(m => m.IsActive);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(m =>
                    m.Name.ToLower().Contains(keyword) ||
                    m.MedicineCode.ToLower().Contains(keyword) ||
                    m.ActiveIngredient.ToLower().Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(m => m.Category.ToLower() == category.Trim().ToLower());

            if (!string.IsNullOrWhiteSpace(manufacturer))
                query = query.Where(m => m.Manufacturer.ToLower() == manufacturer.Trim().ToLower());

            if (!string.IsNullOrWhiteSpace(activeIngredient))
                query = query.Where(m => m.ActiveIngredient.ToLower().Contains(activeIngredient.Trim().ToLower()));

            if (minPrice.HasValue)
                query = query.Where(m => m.SellingPrice >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(m => m.SellingPrice <= maxPrice.Value);

            if (expiryBefore.HasValue)
                query = query.Where(m => m.ExpiryDate.HasValue && m.ExpiryDate.Value.Date <= expiryBefore.Value.Date);

            return await query.OrderBy(m => m.Name).ToListAsync();
        }

        public async Task<(IEnumerable<Medicine> Medicines, int TotalCount)> GetMedicinesPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            string? searchKeyword = null,
            string? category = null,
            bool? lowStockOnly = false,
            bool? nearExpiryOnly = false,
            Expression<Func<Medicine, object>>? orderBy = null,
            bool ascending = true)
        {
            var query = Query();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                searchKeyword = searchKeyword.Trim().ToLower();
                query = query.Where(m =>
                    m.Name.ToLower().Contains(searchKeyword) ||
                    m.MedicineCode.ToLower().Contains(searchKeyword) ||
                    m.ActiveIngredient.ToLower().Contains(searchKeyword));
            }

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(m => m.Category.ToLower() == category.Trim().ToLower());

            if (lowStockOnly == true)
                query = query.Where(m => m.CurrentStock <= m.MinimumStock);

            if (nearExpiryOnly == true)
            {
                var cutoffDate = DateTime.Today.AddDays(30);
                query = query.Where(m =>
                    m.ExpiryDate.HasValue && m.ExpiryDate.Value.Date <= cutoffDate);
            }

            // Count total
            var totalCount = await query.CountAsync();

            // Apply ordering
            if (orderBy != null)
            {
                query = ascending ? query.OrderBy(orderBy) : query.OrderByDescending(orderBy);
            }
            else
            {
                query = query.OrderBy(m => m.Name);
            }

            // Apply paging
            var medicines = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (medicines, totalCount);
        }

        public async Task<IEnumerable<Medicine>> GetLowStockMedicinesAsync(int additionalThreshold = 0)
        {
            return await Query()
                .Where(m => m.IsActive && m.CurrentStock <= m.MinimumStock + additionalThreshold)
                .OrderBy(m => m.CurrentStock)
                .ToListAsync();
        }

        public async Task<IEnumerable<Medicine>> GetNearExpiryMedicinesAsync(int daysAhead = 30)
        {
            var cutoffDate = DateTime.Today.AddDays(daysAhead);
            return await Query()
                .Where(m => m.IsActive &&
                           m.ExpiryDate.HasValue &&
                           m.ExpiryDate.Value.Date <= cutoffDate)
                .OrderBy(m => m.ExpiryDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Medicine>> GetExpiredMedicinesAsync()
        {
            return await Query()
                .Where(m => m.IsActive &&
                           m.ExpiryDate.HasValue &&
                           m.ExpiryDate.Value.Date < DateTime.Today)
                .OrderBy(m => m.ExpiryDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<(Medicine Medicine, int PrescriptionCount)>> GetTopPrescribedMedicinesAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            return await _context.Prescriptions
                .Where(p => p.Examination.ExaminationDate.Date >= fromDate.Date &&
                           p.Examination.ExaminationDate.Date <= toDate.Date)
                .GroupBy(p => p.Medicine)
                .Select(g => new { Medicine = g.Key, Count = g.Sum(p => p.Quantity) })
                .OrderByDescending(x => x.Count)
                .Take(topCount)
                .Select(x => new ValueTuple<Medicine, int>(x.Medicine!, x.Count))
                .ToListAsync();
        }

        public async Task<IEnumerable<(Medicine Medicine, decimal TotalRevenue)>> GetTopRevenueMedicinesAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            return await _context.Prescriptions
                .Where(p => p.Examination.ExaminationDate.Date >= fromDate.Date &&
                           p.Examination.ExaminationDate.Date <= toDate.Date)
                .GroupBy(p => p.Medicine)
                .Select(g => new { Medicine = g.Key, Revenue = g.Sum(p => p.Quantity * p.UnitPrice) })
                .OrderByDescending(x => x.Revenue)
                .Take(topCount)
                .Select(x => new ValueTuple<Medicine, decimal>(x.Medicine!, x.Revenue))
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetStockByCategoryAsync()
        {
            return await Query()
                .Where(m => m.IsActive)
                .GroupBy(m => m.Category ?? "Khác")
                .Select(g => new { Category = g.Key, TotalStock = g.Sum(m => m.CurrentStock) })
                .ToDictionaryAsync(k => k.Category, v => v.TotalStock);
        }

        public async Task<Dictionary<string, int>> GetMedicineCountByManufacturerAsync()
        {
            return await Query()
                .Where(m => m.IsActive)
                .GroupBy(m => m.Manufacturer ?? "Không rõ")
                .Select(g => new { Manufacturer = g.Key, Count = g.Count() })
                .ToDictionaryAsync(k => k.Manufacturer, v => v.Count);
        }

        public async Task<bool> IsMedicineExistAsync(string name, string activeIngredient, string? manufacturer = null)
        {
            var query = Query().Where(m =>
                m.Name.Trim().ToLower() == name.Trim().ToLower() &&
                m.ActiveIngredient.Trim().ToLower() == activeIngredient.Trim().ToLower());

            if (!string.IsNullOrWhiteSpace(manufacturer))
                query = query.Where(m => m.Manufacturer.Trim().ToLower() == manufacturer.Trim().ToLower());

            return await query.AnyAsync();
        }

        public async Task<bool> DecreaseStockAsync(int medicineId, int quantity)
        {
            var medicine = await GetByIdAsync(medicineId);
            if (medicine == null || medicine.CurrentStock < quantity)
                return false;

            medicine.CurrentStock -= quantity;
            await UpdateAsync(medicine);
            return true;
        }

        public async Task<bool> IncreaseStockAsync(int medicineId, int quantity)
        {
            var medicine = await GetByIdAsync(medicineId);
            if (medicine == null)
                return false;

            medicine.CurrentStock += quantity;
            await UpdateAsync(medicine);
            return true;
        }

        public async Task<IEnumerable<MedicineTransaction>> GetStockHistoryAsync(int medicineId, DateTime? fromDate = null, DateTime? toDate = null)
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

            return await query
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Medicine>> GetActiveMedicinesAsync()
        {
            return await Query()
                .Where(m => m.IsActive)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Medicine>> SearchAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return await GetActiveMedicinesAsync();

            keyword = keyword.ToLower().Trim();

            return await Query()
                .Where(m => m.IsActive &&
                           (m.Name.ToLower().Contains(keyword) ||
                            m.MedicineCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            m.ActiveIngredient.ToLower().Contains(keyword)))
                .OrderBy(m => m.Name)
                .Take(50)
                .ToListAsync();
        }
    }
}