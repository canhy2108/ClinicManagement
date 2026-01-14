using ClinicManagement.Entities;
using System.Linq.Expressions;

namespace ClinicManagement.Data.Interfaces
{
    public interface IMedicineRepository : IRepository<Medicine>
    {
        Task<Medicine?> GetByMedicineCodeAsync(string medicineCode);
        Task<string> GenerateNewMedicineCodeAsync();
        Task<Medicine?> GetMedicineWithRecentTransactionsAsync(int medicineId, int transactionCount = 10);
        Task<IEnumerable<Medicine>> AdvancedSearchAsync(
            string? keyword = null,
            string? category = null,
            string? manufacturer = null,
            string? activeIngredient = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            DateTime? expiryBefore = null);
        Task<(IEnumerable<Medicine> Medicines, int TotalCount)> GetMedicinesPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            string? searchKeyword = null,
            string? category = null,
            bool? lowStockOnly = false,
            bool? nearExpiryOnly = false,
            Expression<Func<Medicine, object>>? orderBy = null,
            bool ascending = true);
        Task<IEnumerable<Medicine>> GetLowStockMedicinesAsync(int additionalThreshold = 0);
        Task<IEnumerable<Medicine>> GetNearExpiryMedicinesAsync(int daysAhead = 30);
        Task<IEnumerable<Medicine>> GetExpiredMedicinesAsync();
        Task<IEnumerable<(Medicine Medicine, int PrescriptionCount)>> GetTopPrescribedMedicinesAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10);
        Task<IEnumerable<(Medicine Medicine, decimal TotalRevenue)>> GetTopRevenueMedicinesAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10);
        Task<Dictionary<string, int>> GetStockByCategoryAsync();
        Task<Dictionary<string, int>> GetMedicineCountByManufacturerAsync();
        Task<bool> IsMedicineExistAsync(string name, string activeIngredient, string? manufacturer = null);
        Task<bool> DecreaseStockAsync(int medicineId, int quantity);
        Task<bool> IncreaseStockAsync(int medicineId, int quantity);
        Task<IEnumerable<MedicineTransaction>> GetStockHistoryAsync(int medicineId, DateTime? fromDate = null, DateTime? toDate = null);
        Task<IEnumerable<Medicine>> SearchAsync(string keyword);
        Task<IEnumerable<Medicine>> GetActiveMedicinesAsync();
    }
}