using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Entities
{
    public class Prescription
    {
        public int PrescriptionId { get; set; }

        public int ExaminationId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn thuốc")]
        public int MedicineId { get; set; }

        [Range(1, 1000, ErrorMessage = "Số lượng phải từ 1 đến 1000")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Liều dùng là bắt buộc")]
        [StringLength(200)]
        public string Dosage { get; set; } = string.Empty;

        [StringLength(500)]
        public string UsageInstructions { get; set; } = string.Empty;

        [Range(0, 10000000, ErrorMessage = "Đơn giá không hợp lệ")]
        public decimal UnitPrice { get; set; }

        public Examination Examination { get; set; } = null!;
        public Medicine Medicine { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
