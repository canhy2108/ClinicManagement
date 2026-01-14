using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Entities
{
    public class Medicine
    {
        public int MedicineId { get; set; }

        [Required(ErrorMessage = "Mã thuốc là bắt buộc")]
        [StringLength(20)]
        public string MedicineCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên thuốc là bắt buộc")]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Đơn vị là bắt buộc")]
        [StringLength(50)]
        public string Unit { get; set; } = string.Empty;

        [StringLength(200)]
        public string ActiveIngredient { get; set; } = string.Empty;

        [Range(0, 10000000, ErrorMessage = "Giá nhập không hợp lệ")]
        public decimal PurchasePrice { get; set; }

        [Range(0, 10000000, ErrorMessage = "Giá bán không hợp lệ")]
        public decimal SellingPrice { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho không được âm")]
        public int CurrentStock { get; set; } = 0;

        [Range(0, 1000, ErrorMessage = "Ngưỡng tồn kho tối thiểu không hợp lệ")]
        public int MinimumStock { get; set; } = 10;

        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }

        [StringLength(200)]
        public string Manufacturer { get; set; } = string.Empty;

        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<MedicineTransaction> Transactions { get; set; } = new List<MedicineTransaction>();
        public string Country { get; set; }
        public string Description { get; set; }
    }
}
