using System.ComponentModel.DataAnnotations;
using ClinicManagement.Entities;

namespace ClinicManagement.Entities
{
    public class MedicineTransaction
    {
        public int TransactionId { get; set; }

        [Range(1, int.MaxValue)]
        public int MedicineId { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string TransactionType { get; set; } = string.Empty; // Import, Export, Adjustment

        [Range(-10000, 10000, ErrorMessage = "Số lượng thay đổi không hợp lệ")]
        public int Quantity { get; set; }

        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        public int? RelatedExaminationId { get; set; }

        public Medicine Medicine { get; set; } = null!;
        public Examination? RelatedExamination { get; set; }
        public int? PerformedByUserId { get; set; }
        public User? PerformedBy { get; set; }
    }
}
