using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.UnitOfWork;
using ClinicManagement.Data;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace ClinicManagement.Business.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IAuthenticationService _authService;
        private readonly IDbContextFactory<ClinicDbContext> _contextFactory;

        public MedicineService(
            IUnitOfWork unitOfWork,
            IAuditService auditService,
            IAuthenticationService authService,
            IDbContextFactory<ClinicDbContext> contextFactory)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _authService = authService;
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        #region CRUD Operations

        public async Task<Result<MedicineDetailDto>> CreateMedicineAsync(MedicineCreateDto dto, int currentUserId)
        {
            try
            {
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "CanManageMedicine");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result<MedicineDetailDto>.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                // Validate DTO
                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(dto);
                if (!Validator.TryValidateObject(dto, validationContext, validationResults, true))
                    return Result<MedicineDetailDto>.Fail(validationResults.Select(v => v.ErrorMessage!).ToList());

                // Kiểm tra trùng tên + hoạt chất + nhà sản xuất
                var exists = await _unitOfWork.Medicines.IsMedicineExistAsync(
                    dto.Name, dto.ActiveIngredient, dto.Manufacturer);
                if (exists)
                    return Result<MedicineDetailDto>.Fail(
                        "Thuốc với tên, hoạt chất và nhà sản xuất này đã tồn tại.",
                        "DUPLICATE_MEDICINE");

                await _unitOfWork.BeginTransactionAsync();

                // Tạo entity từ DTO
                var medicine = dto.ToEntity();
                medicine.MedicineCode = await _unitOfWork.Medicines.GenerateNewMedicineCodeAsync();
                medicine.CurrentStock = 0; // Ban đầu chưa nhập kho

                var created = await _unitOfWork.Medicines.AddAsync(medicine);

                await _auditService.LogAsync(currentUserId, "CreateMedicine", "Medicine", created.MedicineId,
                    $"Tạo thuốc mới: {medicine.Name} - {medicine.MedicineCode}");

                await _unitOfWork.CommitTransactionAsync();

                return Result<MedicineDetailDto>.Success(
                    created.ToMedicineDetailDto(),
                    "Tạo thuốc thành công!");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<MedicineDetailDto>.Fail($"Lỗi tạo thuốc: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<MedicineDetailDto>> UpdateMedicineAsync(int medicineId, MedicineUpdateDto dto, int currentUserId)
        {
            try
            {
                if (medicineId != dto.MedicineId)
                    return Result<MedicineDetailDto>.Fail("ID thuốc không khớp.", "ID_MISMATCH");

                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "CanManageMedicine");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result<MedicineDetailDto>.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                // Validate DTO
                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(dto);
                if (!Validator.TryValidateObject(dto, validationContext, validationResults, true))
                    return Result<MedicineDetailDto>.Fail(validationResults.Select(v => v.ErrorMessage!).ToList());

                var existing = await _unitOfWork.Medicines.GetByIdAsync(medicineId);
                if (existing == null)
                    return Result<MedicineDetailDto>.Fail(Constants.Messages.DataNotFound);

                // Kiểm tra trùng (trừ chính nó)
                var exists = await _unitOfWork.Medicines.Query()
                    .AnyAsync(m => m.Name == dto.Name &&
                                   m.ActiveIngredient == dto.ActiveIngredient &&
                                   m.Manufacturer == dto.Manufacturer &&
                                   m.MedicineId != medicineId);
                if (exists)
                    return Result<MedicineDetailDto>.Fail(
                        "Thuốc với tên, hoạt chất và nhà sản xuất này đã tồn tại.",
                        "DUPLICATE_MEDICINE");

                // Cập nhật entity
                var medicine = dto.ToEntity();
                medicine.MedicineCode = existing.MedicineCode; // Giữ nguyên mã
                medicine.CurrentStock = existing.CurrentStock; // Giữ nguyên tồn kho
                medicine.IsActive = existing.IsActive; // Giữ nguyên trạng thái

                await _unitOfWork.Medicines.UpdateAsync(medicine);

                await _auditService.LogAsync(currentUserId, "UpdateMedicine", "Medicine", medicineId,
                    $"Cập nhật thuốc: {medicine.Name}");

                return Result<MedicineDetailDto>.Success(
                    medicine.ToMedicineDetailDto(),
                    Constants.Messages.UpdateSuccess);
            }
            catch (Exception ex)
            {
                return Result<MedicineDetailDto>.Fail($"Lỗi cập nhật thuốc: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result> DeleteMedicineAsync(int medicineId, int currentUserId)
        {
            try
            {
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "CanManageMedicine");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                var medicine = await _unitOfWork.Medicines.GetByIdAsync(medicineId);
                if (medicine == null)
                    return Result.Fail(Constants.Messages.DataNotFound);

                // Kiểm tra đã kê đơn chưa
                var usedInPrescription = await _unitOfWork.Prescriptions.Query()
                    .AnyAsync(p => p.MedicineId == medicineId);

                if (usedInPrescription)
                {
                    // Soft delete nếu đã có lịch sử
                    medicine.IsActive = false;
                    await _unitOfWork.Medicines.UpdateAsync(medicine);

                    await _auditService.LogAsync(currentUserId, "SoftDeleteMedicine", "Medicine", medicineId,
                        $"Ẩn thuốc (đã có lịch sử kê đơn): {medicine.Name}");

                    return Result.Success("Thuốc đã được ẩn (soft delete) do đã có lịch sử kê đơn.");
                }
                else
                {
                    // Hard delete nếu chưa sử dụng
                    await _unitOfWork.Medicines.DeleteAsync(medicine);

                    await _auditService.LogAsync(currentUserId, "HardDeleteMedicine", "Medicine", medicineId,
                        $"Xóa thuốc hoàn toàn: {medicine.Name}");

                    return Result.Success(Constants.Messages.DeleteSuccess);
                }
            }
            catch (Exception ex)
            {
                return Result.Fail($"Lỗi xóa thuốc: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result> RestoreMedicineAsync(int medicineId, int currentUserId)
        {
            try
            {
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "CanManageMedicine");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                var medicine = await _unitOfWork.Medicines.GetByIdAsync(medicineId);
                if (medicine == null)
                    return Result.Fail(Constants.Messages.DataNotFound);

                if (medicine.IsActive)
                    return Result.Fail("Thuốc đang hoạt động, không cần khôi phục.");

                medicine.IsActive = true;
                await _unitOfWork.Medicines.UpdateAsync(medicine);

                await _auditService.LogAsync(currentUserId, "RestoreMedicine", "Medicine", medicineId,
                    $"Khôi phục thuốc: {medicine.Name}");

                return Result.Success("Khôi phục thuốc thành công!");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Lỗi khôi phục: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        #endregion

        #region Query Operations

        public async Task<Result<List<MedicineListDto>>> GetAllActiveMedicinesAsync()
        {
            await using var context = _contextFactory.CreateDbContext();
            var medicines = await context.Medicines
                .Where(m => m.IsActive && (m.ExpiryDate == null || m.ExpiryDate > DateTime.Today))
                .Select(m => new MedicineListDto
                {
                    MedicineId = m.MedicineId,
                    Name = m.Name,
                    SellingPrice = m.SellingPrice,
                    // ... các trường cần
                })
                .OrderBy(m => m.Name)
                .ToListAsync();

            return Result<List<MedicineListDto>>.Success(medicines);
        }

        public async Task<Result<MedicineDetailDto>> GetMedicineDetailAsync(int medicineId)
        {
            var medicine = await _unitOfWork.Medicines.GetMedicineWithRecentTransactionsAsync(medicineId, 20);
            if (medicine == null)
                return Result<MedicineDetailDto>.Fail(Constants.Messages.DataNotFound);

            return Result<MedicineDetailDto>.Success(medicine.ToMedicineDetailDto());
        }

        public async Task<Result<MedicineDetailDto>> GetMedicineByCodeAsync(string medicineCode)
        {
            var medicine = await _unitOfWork.Medicines.GetByMedicineCodeAsync(medicineCode);
            if (medicine == null)
                return Result<MedicineDetailDto>.Fail("Không tìm thấy thuốc với mã này.", "MEDICINE_NOT_FOUND");

            return Result<MedicineDetailDto>.Success(medicine.ToMedicineDetailDto());
        }

        public async Task<PagedResult<IEnumerable<MedicineListDto>>> GetMedicinesPagedAsync(
            int pageIndex, int pageSize, string? searchKeyword, string? category, string? manufacturer,
            string? activeIngredient, decimal? minPrice, decimal? maxPrice, bool? lowStockOnly,
            bool? nearExpiryOnly, bool? expiredOnly, bool? activeOnly,
            Expression<Func<Medicine, object>>? orderBy, bool ascending)
        {
            try
            {
                // Build predicate
                Expression<Func<Medicine, bool>>? predicate = m =>
                    (string.IsNullOrWhiteSpace(searchKeyword) ||
                     m.Name.Contains(searchKeyword) ||
                     m.MedicineCode.Contains(searchKeyword) ||
                     m.ActiveIngredient.Contains(searchKeyword)) &&
                    (string.IsNullOrWhiteSpace(category) || m.Category == category) &&
                    (string.IsNullOrWhiteSpace(manufacturer) || m.Manufacturer == manufacturer) &&
                    (string.IsNullOrWhiteSpace(activeIngredient) || m.ActiveIngredient.Contains(activeIngredient)) &&
                    (!minPrice.HasValue || m.SellingPrice >= minPrice.Value) &&
                    (!maxPrice.HasValue || m.SellingPrice <= maxPrice.Value) &&
                    (!lowStockOnly.GetValueOrDefault() || m.CurrentStock <= m.MinimumStock) &&
                    (!nearExpiryOnly.GetValueOrDefault() ||
                     (m.ExpiryDate.HasValue && m.ExpiryDate.Value.Date <= DateTime.Today.AddDays(30))) &&
                    (!expiredOnly.GetValueOrDefault() ||
                     (m.ExpiryDate.HasValue && m.ExpiryDate.Value.Date < DateTime.Today)) &&
                    (!activeOnly.GetValueOrDefault() || m.IsActive);

                // Order by
                Func<IQueryable<Medicine>, IOrderedQueryable<Medicine>>? orderFunc = null;
                if (orderBy != null)
                {
                    orderFunc = ascending ? q => q.OrderBy(orderBy) : q => q.OrderByDescending(orderBy);
                }
                else
                {
                    orderFunc = q => q.OrderBy(m => m.Name);
                }

                var (medicines, total) = await _unitOfWork.Medicines.GetMedicinesPagedAsync(
                    pageIndex, pageSize, searchKeyword, category, lowStockOnly, nearExpiryOnly, orderBy, ascending);

                // Apply additional filtering that wasn't in repository
                var filteredMedicines = medicines.AsQueryable().Where(predicate.Compile());

                var medicineDtos = filteredMedicines.ToMedicineListDtos();

                return PagedResult<IEnumerable<MedicineListDto>>.Success(
                    medicineDtos, total, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                return (PagedResult<IEnumerable<MedicineListDto>>)PagedResult<IEnumerable<MedicineListDto>>.Fail(
                    $"Lỗi lấy danh sách thuốc: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<IEnumerable<MedicineListDto>>> SearchMedicinesAsync(string keyword, int limit = 20)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Result<IEnumerable<MedicineListDto>>.Fail("Từ khóa tìm kiếm không được để trống.");

            var medicines = await _unitOfWork.Medicines.SearchAsync(keyword);
            var result = medicines.Take(limit).ToMedicineListDtos();

            return Result<IEnumerable<MedicineListDto>>.Success(result);
        }

        #endregion

        #region Stock Management

        public async Task<Result<MedicineListDto>> ImportStockAsync(MedicineImportDto dto, int currentUserId)
        {
            try
            {
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "CanManageMedicine");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result<MedicineListDto>.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(dto);
                if (!Validator.TryValidateObject(dto, validationContext, validationResults, true))
                    return Result<MedicineListDto>.Fail(validationResults.Select(v => v.ErrorMessage!).ToList());

                var medicine = await _unitOfWork.Medicines.GetByIdAsync(dto.MedicineId);
                if (medicine == null)
                    return Result<MedicineListDto>.Fail(Constants.Messages.DataNotFound);

                if (!medicine.IsActive)
                    return Result<MedicineListDto>.Fail("Không thể nhập kho cho thuốc đã ngừng hoạt động.");

                await _unitOfWork.BeginTransactionAsync();

                if (dto.PurchasePrice > 0) medicine.PurchasePrice = dto.PurchasePrice;
                if (dto.ExpiryDate.HasValue) medicine.ExpiryDate = dto.ExpiryDate;

                medicine.CurrentStock += dto.Quantity;
                await _unitOfWork.Medicines.UpdateAsync(medicine);

                var transaction = new MedicineTransaction
                {
                    MedicineId = dto.MedicineId,
                    TransactionDate = DateTime.Now,
                    TransactionType = "Import",
                    Quantity = dto.Quantity,
                    Reason = dto.Reason,
                    PerformedByUserId = currentUserId
                };
                await _unitOfWork.MedicineTransactions.AddAsync(transaction);

                await _auditService.LogAsync(currentUserId, "ImportStock", "Medicine", dto.MedicineId,
                    $"Nhập kho {dto.Quantity} {medicine.Unit} thuốc {medicine.Name} - Lý do: {dto.Reason}");

                await _unitOfWork.CommitTransactionAsync();

                return Result<MedicineListDto>.Success(
                    medicine.ToMedicineListDto(),
                    $"Nhập kho thành công {dto.Quantity} {medicine.Unit}");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<MedicineListDto>.Fail($"Lỗi nhập kho: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<MedicineListDto>> AdjustStockAsync(MedicineStockAdjustDto dto, int currentUserId)
        {
            try
            {
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "CanManageMedicine");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result<MedicineListDto>.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(dto);
                if (!Validator.TryValidateObject(dto, validationContext, validationResults, true))
                    return Result<MedicineListDto>.Fail(validationResults.Select(v => v.ErrorMessage!).ToList());

                var medicine = await _unitOfWork.Medicines.GetByIdAsync(dto.MedicineId);
                if (medicine == null)
                    return Result<MedicineListDto>.Fail(Constants.Messages.DataNotFound);

                if (!medicine.IsActive)
                    return Result<MedicineListDto>.Fail("Không thể điều chỉnh kho cho thuốc đã ngừng hoạt động.");

                if (medicine.CurrentStock + dto.Quantity < 0)
                    return Result<MedicineListDto>.Fail("Không thể điều chỉnh dẫn đến tồn kho âm.", "NEGATIVE_STOCK");

                await _unitOfWork.BeginTransactionAsync();

                medicine.CurrentStock += dto.Quantity;
                await _unitOfWork.Medicines.UpdateAsync(medicine);

                var transaction = new MedicineTransaction
                {
                    MedicineId = dto.MedicineId,
                    TransactionDate = DateTime.Now,
                    TransactionType = "Adjustment",
                    Quantity = dto.Quantity,
                    Reason = dto.Reason,
                    PerformedByUserId = currentUserId
                };
                await _unitOfWork.MedicineTransactions.AddAsync(transaction);

                await _auditService.LogAsync(currentUserId, "AdjustStock", "Medicine", dto.MedicineId,
                    $"Điều chỉnh kho {dto.Quantity:+#;-#;0} - Tồn mới: {medicine.CurrentStock} - Lý do: {dto.Reason}");

                await _unitOfWork.CommitTransactionAsync();

                return Result<MedicineListDto>.Success(medicine.ToMedicineListDto(), "Điều chỉnh kho thành công!");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<MedicineListDto>.Fail($"Lỗi điều chỉnh kho: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<MedicineListDto>> ExportStockAsync(MedicineStockAdjustDto dto, int currentUserId)
        {
            try
            {
                var permissionResult = await _authService.HasPermissionAsync(currentUserId, "CanManageMedicine");
                if (!permissionResult.IsSuccess || !permissionResult.Data)
                    return Result<MedicineListDto>.Fail(Constants.Messages.Unauthorized, "UNAUTHORIZED");

                // Validate DTO
                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(dto);
                if (!Validator.TryValidateObject(dto, validationContext, validationResults, true))
                    return Result<MedicineListDto>.Fail(validationResults.Select(v => v.ErrorMessage!).ToList());

                if (dto.Quantity <= 0)
                    return Result<MedicineListDto>.Fail("Số lượng xuất kho phải lớn hơn 0.", "INVALID_QUANTITY");

                var medicine = await _unitOfWork.Medicines.GetByIdAsync(dto.MedicineId);
                if (medicine == null)
                    return Result<MedicineListDto>.Fail(Constants.Messages.DataNotFound);

                if (!medicine.IsActive)
                    return Result<MedicineListDto>.Fail("Không thể xuất kho cho thuốc đã ngừng hoạt động.");

                if (medicine.CurrentStock < dto.Quantity)
                    return Result<MedicineListDto>.Fail($"Tồn kho không đủ. Hiện có: {medicine.CurrentStock}", "INSUFFICIENT_STOCK");

                await _unitOfWork.BeginTransactionAsync();

                medicine.CurrentStock -= dto.Quantity;
                await _unitOfWork.Medicines.UpdateAsync(medicine);

                var transaction = new MedicineTransaction
                {
                    MedicineId = dto.MedicineId,
                    TransactionDate = DateTime.Now,
                    TransactionType = "Export",
                    Quantity = -dto.Quantity,
                    Reason = dto.Reason,
                    PerformedByUserId = currentUserId
                };
                await _unitOfWork.MedicineTransactions.AddAsync(transaction);

                await _auditService.LogAsync(currentUserId, "ExportStock", "Medicine", dto.MedicineId,
                    $"Xuất kho {dto.Quantity} {medicine.Unit} - Lý do: {dto.Reason}");

                await _unitOfWork.CommitTransactionAsync();

                return Result<MedicineListDto>.Success(
                    medicine.ToMedicineListDto(),
                    $"Xuất kho thành công {dto.Quantity} {medicine.Unit}");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<MedicineListDto>.Fail($"Lỗi xuất kho: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        #endregion

        #region Alerts & Warnings

        public async Task<Result<IEnumerable<MedicineListDto>>> GetLowStockMedicinesAsync(int additionalThreshold = 0)
        {
            try
            {
                var medicines = await _unitOfWork.Medicines.GetLowStockMedicinesAsync(additionalThreshold);
                var result = medicines.ToMedicineListDtos();
                return Result<IEnumerable<MedicineListDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<MedicineListDto>>.Fail($"Lỗi lấy thuốc tồn thấp: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<IEnumerable<MedicineListDto>>> GetNearExpiryMedicinesAsync(int daysAhead = Constants.NearExpiryWarningDays)
        {
            try
            {
                var medicines = await _unitOfWork.Medicines.GetNearExpiryMedicinesAsync(daysAhead);
                var result = medicines.ToMedicineListDtos();
                return Result<IEnumerable<MedicineListDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<MedicineListDto>>.Fail($"Lỗi lấy thuốc sắp hết hạn: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<IEnumerable<MedicineListDto>>> GetExpiredMedicinesAsync()
        {
            try
            {
                var medicines = await _unitOfWork.Medicines.GetExpiredMedicinesAsync();
                var result = medicines.ToMedicineListDtos();
                return Result<IEnumerable<MedicineListDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<MedicineListDto>>.Fail($"Lỗi lấy thuốc hết hạn: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        #endregion

        #region Statistics & Reports

        public async Task<Result<IEnumerable<TopPrescribedMedicineDto>>> GetTopPrescribedMedicinesAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            try
            {
                var result = await _unitOfWork.Medicines.GetTopPrescribedMedicinesAsync(fromDate, toDate, topCount);
                var dtos = result.Select(x => new TopPrescribedMedicineDto
                {
                    Medicine = x.Medicine.ToMedicineListDto(),
                    PrescriptionCount = x.PrescriptionCount
                }).ToList();

                return Result<IEnumerable<TopPrescribedMedicineDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TopPrescribedMedicineDto>>.Fail(
                    $"Lỗi lấy top thuốc kê đơn: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<IEnumerable<TopRevenueMedicineDto>>> GetTopRevenueMedicinesAsync(
            DateTime fromDate, DateTime toDate, int topCount = 10)
        {
            try
            {
                var result = await _unitOfWork.Medicines.GetTopRevenueMedicinesAsync(fromDate, toDate, topCount);
                var dtos = result.Select(x => new TopRevenueMedicineDto
                {
                    Medicine = x.Medicine.ToMedicineListDto(),
                    TotalRevenue = x.TotalRevenue
                }).ToList();

                return Result<IEnumerable<TopRevenueMedicineDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TopRevenueMedicineDto>>.Fail(
                    $"Lỗi lấy top thuốc doanh thu: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<Dictionary<string, int>>> GetStockByCategoryAsync()
        {
            try
            {
                var result = await _unitOfWork.Medicines.GetStockByCategoryAsync();
                return Result<Dictionary<string, int>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<string, int>>.Fail(
                    $"Lỗi thống kê tồn kho theo danh mục: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<Dictionary<string, int>>> GetMedicineCountByManufacturerAsync()
        {
            try
            {
                var result = await _unitOfWork.Medicines.GetMedicineCountByManufacturerAsync();
                return Result<Dictionary<string, int>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<string, int>>.Fail(
                    $"Lỗi thống kê thuốc theo nhà sản xuất: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public IUnitOfWork Get_unitOfWork()
        {
            return _unitOfWork;
        }

        public async Task<PagedResult<IEnumerable<MedicineTransactionDto>>> GetStockHistoryAsync(
            int pageIndex, int pageSize, int? medicineId, 
            DateTime? fromDate, DateTime? toDate, string? transactionType,
            Expression<Func<MedicineTransaction, object>>? orderBy, bool ascending)
        {
            try
            {
                // Gọi phương thức mà không gán vào biến (nếu nó trả về void)
                await _unitOfWork.MedicineTransactions.GetTransactionsPagedAsync(
                    pageIndex, pageSize, medicineId, transactionType,
                    fromDate, toDate, orderBy, ascending);

                // Nếu phương thức thực sự trả về void, bạn cần lấy dữ liệu theo cách khác
                // Giả sử bạn cần lấy dữ liệu từ nguồn khác
                var transactions = await _unitOfWork.MedicineTransactions.GetAllAsync();
                var total = await _unitOfWork.MedicineTransactions.CountAsync();

                var dtos = transactions.Select(t => new MedicineTransactionDto
                {
                    TransactionId = t.TransactionId,
                    MedicineId = t.MedicineId,
                    MedicineName = t.Medicine?.Name ?? string.Empty,
                    MedicineCode = t.Medicine?.MedicineCode ?? string.Empty,
                    TransactionDate = t.TransactionDate,
                    TransactionType = t.TransactionType,
                    Quantity = t.Quantity,
                    Reason = t.Reason,
                    RelatedExaminationId = t.RelatedExaminationId,
                    PerformedBy = t.PerformedBy?.FullName ?? string.Empty,
                    PerformedByUserId = t.PerformedByUserId
                }).ToList();

                return PagedResult<IEnumerable<MedicineTransactionDto>>.Success(
                    dtos, total, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                return (PagedResult<IEnumerable<MedicineTransactionDto>>)PagedResult<IEnumerable<MedicineTransactionDto>>.Fail(
                    $"Lỗi lấy danh sách giao dịch: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        #endregion

        #region Business Validation

        public async Task<Result> ValidateMedicineForPrescriptionAsync(int medicineId, int quantity)
        {
            try
            {
                if (quantity <= 0)
                    return Result.Fail("Số lượng thuốc phải lớn hơn 0.", "INVALID_QUANTITY");

                var medicine = await _unitOfWork.Medicines.GetByIdAsync(medicineId);
                if (medicine == null)
                    return Result.Fail("Thuốc không tồn tại.", "MEDICINE_NOT_FOUND");

                if (!medicine.IsActive)
                    return Result.Fail("Thuốc đã ngừng hoạt động.", "MEDICINE_INACTIVE");

                if (medicine.CurrentStock < quantity)
                    return Result.Fail(
                        $"Tồn kho không đủ. Hiện có: {medicine.CurrentStock}, cần: {quantity}",
                        "INSUFFICIENT_STOCK");

                if (medicine.ExpiryDate.HasValue && medicine.ExpiryDate.Value.Date < DateTime.Today)
                    return Result.Fail(
                        $"Thuốc đã hết hạn từ {medicine.ExpiryDate.Value:dd/MM/yyyy}",
                        "MEDICINE_EXPIRED");

                return Result.Success("Thuốc hợp lệ để kê đơn.");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Lỗi kiểm tra thuốc: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<MedicineListDto>> DecreaseStockForPrescriptionAsync(
            int medicineId, int quantity, int currentUserId, int examinationId)
        {
            try
            {
                var validationResult = await ValidateMedicineForPrescriptionAsync(medicineId, quantity);
                if (!validationResult.IsSuccess)
                    return Result<MedicineListDto>.Fail(validationResult.Message, validationResult.ErrorCode);

                var medicine = await _unitOfWork.Medicines.GetByIdAsync(medicineId);

                await _unitOfWork.BeginTransactionAsync();

                medicine.CurrentStock -= quantity;
                await _unitOfWork.Medicines.UpdateAsync(medicine);

                var transaction = new MedicineTransaction
                {
                    MedicineId = medicineId,
                    TransactionDate = DateTime.Now,
                    TransactionType = "Prescription",
                    Quantity = -quantity,
                    Reason = $"Xuất kho cho đơn thuốc #{examinationId}",
                    RelatedExaminationId = examinationId,
                    PerformedByUserId = currentUserId
                };
                await _unitOfWork.MedicineTransactions.AddAsync(transaction);

                await _auditService.LogAsync(currentUserId, "PrescriptionExport", "Medicine", medicineId,
                    $"Xuất kho {quantity} {medicine.Unit} cho đơn thuốc #{examinationId}");

                await _unitOfWork.CommitTransactionAsync();

                return Result<MedicineListDto>.Success(
                    medicine.ToMedicineListDto(),
                    $"Xuất kho thành công {quantity} {medicine.Unit} cho đơn thuốc");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<MedicineListDto>.Fail($"Lỗi xuất kho cho đơn thuốc: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        #endregion

        #region Transaction Management

        public async Task<Result<MedicineTransactionDto>> GetTransactionByIdAsync(int transactionId)
        {
            try
            {
                var transaction = await _unitOfWork.MedicineTransactions.GetByIdAsync(transactionId);
                if (transaction == null)
                    return Result<MedicineTransactionDto>.Fail("Giao dịch không tồn tại.", "TRANSACTION_NOT_FOUND");

                var dto = new MedicineTransactionDto
                {
                    TransactionId = transaction.TransactionId,
                    MedicineId = transaction.MedicineId,
                    MedicineName = transaction.Medicine?.Name ?? string.Empty,
                    MedicineCode = transaction.Medicine?.MedicineCode ?? string.Empty,
                    TransactionDate = transaction.TransactionDate,
                    TransactionType = transaction.TransactionType,
                    Quantity = transaction.Quantity,
                    Reason = transaction.Reason,
                    RelatedExaminationId = transaction.RelatedExaminationId,
                    PerformedBy = transaction.PerformedBy?.FullName ?? string.Empty,
                    PerformedByUserId = transaction.PerformedByUserId
                };

                return Result<MedicineTransactionDto>.Success(dto);
            }
            catch (Exception ex)
            {
                return Result<MedicineTransactionDto>.Fail($"Lỗi lấy giao dịch: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<PagedResult<IEnumerable<MedicineTransactionDto>>> GetTransactionsPagedAsync(
    int pageIndex = 1,
    int pageSize = 20,
    int? medicineId = null,
    string? transactionType = null,
    DateTime? fromDate = null,
    DateTime? toDate = null,
    Expression<Func<MedicineTransaction, object>>? orderBy = null,
    bool ascending = false)
        {
            try
            {
                
                var query = _unitOfWork.MedicineTransactions.Query()
                    .Include(t => t.Medicine)
                    .Include(t => t.PerformedBy)
                    .Include(t => t.RelatedExamination);

                if (medicineId.HasValue)
                    query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<MedicineTransaction, Examination?>)query.Where(t => t.MedicineId == medicineId.Value);

                if (!string.IsNullOrWhiteSpace(transactionType))
                    query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<MedicineTransaction, Examination?>)query.Where(t => t.TransactionType == transactionType);

                if (fromDate.HasValue)
                    query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<MedicineTransaction, Examination?>)query.Where(t => t.TransactionDate >= fromDate.Value);

                if (toDate.HasValue)
                    query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<MedicineTransaction, Examination?>)query.Where(t => t.TransactionDate <= toDate.Value);

                var total = await query.CountAsync();

                if (orderBy != null)
                {
                    query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<MedicineTransaction, Examination?>)(ascending ? query.OrderBy(orderBy) : query.OrderByDescending(orderBy));
                }
                else
                {
                    query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<MedicineTransaction, Examination?>)query.OrderByDescending(t => t.TransactionDate);
                }

                var transactions = await query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
                

                var dtos = transactions.Select(t => new MedicineTransactionDto
                {
                    TransactionId = t.TransactionId,
                    MedicineId = t.MedicineId,
                    MedicineName = t.Medicine?.Name ?? string.Empty,
                    MedicineCode = t.Medicine?.MedicineCode ?? string.Empty,
                    TransactionDate = t.TransactionDate,
                    TransactionType = t.TransactionType,
                    Quantity = t.Quantity,
                    StockAfterTransaction = 0, // Cần tính toán nếu có
                    Reason = t.Reason,
                    RelatedExaminationId = t.RelatedExaminationId,
                    PerformedBy = t.PerformedBy?.FullName ?? string.Empty,
                    PerformedByUserId = t.PerformedByUserId
                }).ToList();

                return PagedResult<IEnumerable<MedicineTransactionDto>>.Success(
                    dtos, total, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                return (PagedResult<IEnumerable<MedicineTransactionDto>>)PagedResult<IEnumerable<MedicineTransactionDto>>.Fail(
                    $"Lỗi lấy danh sách giao dịch: {ex.Message}", "SYSTEM_ERROR");
            }
        }

        public async Task<Result<IEnumerable<Medicine>>> GetAllAsync()
        {
            try
            {
                var medicines = await _unitOfWork.Medicines.GetAllAsync();
                return Result<IEnumerable<Medicine>>.Success(medicines, "Lấy danh sách thuốc thành công");
            }
            catch (Exception ex)
            {
                await _auditService.LogSystemAsync("Error", "Medicine", null, ex.Message);
                return Result<IEnumerable<Medicine>>.Fail($"Lỗi khi lấy danh sách thuốc: {ex.Message}");
            }
        }

        public Task<PagedResult<IEnumerable<MedicineTransactionDto>>> GetStockHistoryAsync(int medicineId, int pageIndex = 1, int pageSize = 20, DateTime? fromDate = null, DateTime? toDate = null)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}