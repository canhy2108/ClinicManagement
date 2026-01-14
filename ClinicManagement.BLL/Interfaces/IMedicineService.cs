using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Entities;
using System.Linq.Expressions;

namespace ClinicManagement.Business.Interfaces
{
    public interface IMedicineService
    {
        #region CRUD Operations

        Task<Result<MedicineDetailDto>> CreateMedicineAsync(MedicineCreateDto dto, int currentUserId);
        Task<Result<MedicineDetailDto>> UpdateMedicineAsync(int medicineId, MedicineUpdateDto dto, int currentUserId);
        Task<Result> DeleteMedicineAsync(int medicineId, int currentUserId);
        Task<Result> RestoreMedicineAsync(int medicineId, int currentUserId);

        #endregion

        #region Query Operations

        Task<Result<MedicineDetailDto>> GetMedicineDetailAsync(int medicineId);
        Task<Result<List<MedicineListDto>>> GetAllActiveMedicinesAsync();
        Task<Result<MedicineDetailDto>> GetMedicineByCodeAsync(string medicineCode);
        Task<PagedResult<IEnumerable<MedicineListDto>>> GetMedicinesPagedAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            string? searchKeyword = null,
            string? category = null,
            string? manufacturer = null,
            string? activeIngredient = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool? lowStockOnly = false,
            bool? nearExpiryOnly = false,
            bool? expiredOnly = false,
            bool? activeOnly = true,
            Expression<Func<Medicine, object>>? orderBy = null,
            bool ascending = true);
        Task<Result<IEnumerable<MedicineListDto>>> SearchMedicinesAsync(string keyword, int limit = 20);

        #endregion

        #region Stock Management

        Task<Result<MedicineListDto>> ImportStockAsync(MedicineImportDto dto, int currentUserId);
        Task<Result<MedicineListDto>> AdjustStockAsync(MedicineStockAdjustDto dto, int currentUserId);
        Task<Result<MedicineListDto>> ExportStockAsync(MedicineStockAdjustDto dto, int currentUserId);

        #endregion

        #region Alerts & Warnings

        Task<Result<IEnumerable<MedicineListDto>>> GetLowStockMedicinesAsync(int additionalThreshold = 0);
        Task<Result<IEnumerable<MedicineListDto>>> GetNearExpiryMedicinesAsync(int daysAhead = Constants.NearExpiryWarningDays);
        Task<Result<IEnumerable<MedicineListDto>>> GetExpiredMedicinesAsync();

        #endregion

        #region Statistics & Reports

        Task<Result<IEnumerable<TopPrescribedMedicineDto>>> GetTopPrescribedMedicinesAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10);
        Task<Result<IEnumerable<TopRevenueMedicineDto>>> GetTopRevenueMedicinesAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10);
        Task<Result<Dictionary<string, int>>> GetStockByCategoryAsync();
        Task<Result<Dictionary<string, int>>> GetMedicineCountByManufacturerAsync();
        Task<PagedResult<IEnumerable<MedicineTransactionDto>>> GetStockHistoryAsync(
            int medicineId,
            int pageIndex = 1,
            int pageSize = 20,
            DateTime? fromDate = null,
            DateTime? toDate = null);

        #endregion

        #region Business Validation

        Task<Result> ValidateMedicineForPrescriptionAsync(int medicineId, int quantity);
        Task<Result<MedicineListDto>> DecreaseStockForPrescriptionAsync(int medicineId, int quantity, int currentUserId, int examinationId);

        #endregion

        #region Transaction Management

        Task<Result<MedicineTransactionDto>> GetTransactionByIdAsync(int transactionId);
        Task<PagedResult<IEnumerable<MedicineTransactionDto>>> GetTransactionsPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            int? medicineId = null,
            string? transactionType = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            Expression<Func<MedicineTransaction, object>>? orderBy = null,
            bool ascending = false);
        Task<Result<IEnumerable<Medicine>>> GetAllAsync();

        #endregion
    }

    // DTOs for reports
    public class TopPrescribedMedicineDto
    {
        public MedicineListDto Medicine { get; set; } = null!;
        public int PrescriptionCount { get; set; }
    }

    public class TopRevenueMedicineDto
    {
        public MedicineListDto Medicine { get; set; } = null!;
        public decimal TotalRevenue { get; set; }
    }

    public class MedicineTransactionDto
    {
        public int TransactionId { get; set; }
        public int MedicineId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string MedicineCode { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int StockAfterTransaction { get; set; }
        public string Reason { get; set; } = string.Empty;
        public int? RelatedExaminationId { get; set; }
        public string PerformedBy { get; set; } = string.Empty;
        public int? PerformedByUserId { get; set; }
    }
}