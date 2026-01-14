using System;
using System.ComponentModel.DataAnnotations;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.DTOs
{
    public class MedicineCreateDto
    {
        [Required(ErrorMessage = "Tên thuốc là bắt buộc")]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh mục là bắt buộc")]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Đơn vị là bắt buộc")]
        [StringLength(50)]
        public string Unit { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hoạt chất là bắt buộc")]
        [StringLength(200)]
        public string ActiveIngredient { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nhà sản xuất là bắt buộc")]
        [StringLength(200)]
        public string Manufacturer { get; set; } = string.Empty;

        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(0, 10000000, ErrorMessage = "Giá nhập không hợp lệ")]
        public decimal PurchasePrice { get; set; }

        [Range(0, 10000000, ErrorMessage = "Giá bán không hợp lệ")]
        public decimal SellingPrice { get; set; }

        [Range(0, 1000, ErrorMessage = "Tồn kho tối thiểu không hợp lệ")]
        public int MinimumStock { get; set; } = 10;

        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }
    }

    public class MedicineUpdateDto : MedicineCreateDto
    {
        [Required(ErrorMessage = "ID thuốc là bắt buộc")]
        public int MedicineId { get; set; }
    }

    public class MedicineListDto
    {
        public int MedicineId { get; set; }
        public string MedicineCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public decimal SellingPrice { get; set; }
        public string Manufacturer { get; set; } = string.Empty;
        public bool IsLowStock { get; set; }
        public bool IsNearExpiry { get; set; }
        public bool IsExpired { get; set; }
        public bool IsActive { get; set; }
        public object MinimumStock { get; set; }
        public DateTime? ExpiryDate { get; internal set; }
    }

    public class MedicineDetailDto : MedicineUpdateDto
    {
        public string MedicineCode { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public DateTime CreatedAt { get; set; }
        public int PrescriptionCount { get; set; }
        public bool IsActive { get; set; }
        public bool IsLowStock { get; set; }
        public bool IsNearExpiry { get; set; }
        public bool IsExpired { get; set; }
    }

    public class MedicineStockAdjustDto
    {
        [Required(ErrorMessage = "ID thuốc là bắt buộc")]
        public int MedicineId { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc")]
        [Range(-10000, 10000, ErrorMessage = "Số lượng không hợp lệ")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Lý do là bắt buộc")]
        [StringLength(500, MinimumLength = 5)]
        public string Reason { get; set; } = string.Empty;
    }

    public class MedicineImportDto
    {
        [Required(ErrorMessage = "ID thuốc là bắt buộc")]
        public int MedicineId { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc")]
        [Range(1, 10000, ErrorMessage = "Số lượng không hợp lệ")]
        public int Quantity { get; set; }

        [Range(0, 10000000, ErrorMessage = "Giá nhập không hợp lệ")]
        public decimal PurchasePrice { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }

        [Required(ErrorMessage = "Lý do là bắt buộc")]
        [StringLength(500, MinimumLength = 5)]
        public string Reason { get; set; } = string.Empty;
    }

    // Extension methods
    public static class MedicineDtoExtensions
    {
        public static Medicine ToEntity(this MedicineCreateDto dto)
        {
            return new Medicine
            {
                Name = dto.Name.Trim(),
                Category = dto.Category.Trim(),
                Unit = dto.Unit.Trim(),
                ActiveIngredient = dto.ActiveIngredient.Trim(),
                Manufacturer = dto.Manufacturer.Trim(),
                Country = dto.Country?.Trim(),
                Description = dto.Description?.Trim(),
                PurchasePrice = dto.PurchasePrice,
                SellingPrice = dto.SellingPrice,
                MinimumStock = dto.MinimumStock,
                ExpiryDate = dto.ExpiryDate,
                IsActive = true
            };
        }

        public static Medicine ToEntity(this MedicineUpdateDto dto)
        {
            return new Medicine
            {
                MedicineId = dto.MedicineId,
                Name = dto.Name.Trim(),
                Category = dto.Category.Trim(),
                Unit = dto.Unit.Trim(),
                ActiveIngredient = dto.ActiveIngredient.Trim(),
                Manufacturer = dto.Manufacturer.Trim(),
                Country = dto.Country?.Trim(),
                Description = dto.Description?.Trim(),
                PurchasePrice = dto.PurchasePrice,
                SellingPrice = dto.SellingPrice,
                MinimumStock = dto.MinimumStock,
                ExpiryDate = dto.ExpiryDate
            };
        }

        public static MedicineListDto ToMedicineListDto(this Medicine medicine)
        {
            var now = DateTime.Now;
            var expiryDate = medicine.ExpiryDate;
            var isExpired = expiryDate.HasValue && expiryDate.Value.Date < now.Date;
            var isNearExpiry = expiryDate.HasValue &&
                               expiryDate.Value.Date >= now.Date &&
                               expiryDate.Value.Date <= now.AddDays(30).Date;

            return new MedicineListDto
            {
                MedicineId = medicine.MedicineId,
                MedicineCode = medicine.MedicineCode,
                Name = medicine.Name,
                Category = medicine.Category,
                Unit = medicine.Unit,
                CurrentStock = medicine.CurrentStock,
                SellingPrice = medicine.SellingPrice,
                Manufacturer = medicine.Manufacturer,
                IsLowStock = medicine.CurrentStock <= medicine.MinimumStock,
                IsNearExpiry = isNearExpiry,
                IsExpired = isExpired,
                IsActive = medicine.IsActive
            };
        }

        public static MedicineDetailDto ToMedicineDetailDto(this Medicine medicine)
        {
            var now = DateTime.Now;
            var expiryDate = medicine.ExpiryDate;
            var isExpired = expiryDate.HasValue && expiryDate.Value.Date < now.Date;
            var isNearExpiry = expiryDate.HasValue &&
                               expiryDate.Value.Date >= now.Date &&
                               expiryDate.Value.Date <= now.AddDays(30).Date;

            return new MedicineDetailDto
            {
                MedicineId = medicine.MedicineId,
                MedicineCode = medicine.MedicineCode,
                Name = medicine.Name,
                Category = medicine.Category,
                Unit = medicine.Unit,
                ActiveIngredient = medicine.ActiveIngredient,
                Manufacturer = medicine.Manufacturer,
                Country = medicine.Country,
                Description = medicine.Description,
                PurchasePrice = medicine.PurchasePrice,
                SellingPrice = medicine.SellingPrice,
                MinimumStock = medicine.MinimumStock,
                ExpiryDate = medicine.ExpiryDate,
                CurrentStock = medicine.CurrentStock,
                PrescriptionCount = medicine.Prescriptions?.Count ?? 0,
                IsActive = medicine.IsActive,
                IsLowStock = medicine.CurrentStock <= medicine.MinimumStock,
                IsNearExpiry = isNearExpiry,
                IsExpired = isExpired
            };
        }

        public static List<MedicineListDto> ToMedicineListDtos(this IEnumerable<Medicine> medicines)
        {
            return medicines.Select(m => m.ToMedicineListDto()).ToList();
        }
    }
}