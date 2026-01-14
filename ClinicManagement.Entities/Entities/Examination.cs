using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicManagement.Entities;

namespace ClinicManagement.Entities
{
    public class Examination
    {
        public int ExaminationId { get; set; }

        [Required(ErrorMessage = "Mã phiếu khám là bắt buộc")]
        [StringLength(20)]
        public string ExaminationCode { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bệnh nhân")]
        public int PatientId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bác sĩ")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Ngày khám là bắt buộc")]
        [DataType(DataType.DateTime)]
        public DateTime ExaminationDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Triệu chứng là bắt buộc")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Triệu chứng phải từ 5 đến 1000 ký tự")]
        public string Symptoms { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chẩn đoán là bắt buộc")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Chẩn đoán phải từ 5 đến 1000 ký tự")]
        public string Diagnosis { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Notes { get; set; } = string.Empty;

        [Range(0, 1000000, ErrorMessage = "Phí khám phải từ 0 đến 1.000.000")]
        public decimal ExaminationFee { get; set; } = 0;

        public Patient Patient { get; set; } = null!;
        public Doctor Doctor { get; set; } = null!;
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

        public int? CreatedByUserId { get; set; }
        public User? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        [Column(TypeName = "decimal(5,1)")] // Ví dụ: đánh giá từ 0.0 đến 5.0
        public decimal? Rating { get; set; } // nullable để cho phép chưa đánh giá
        public TimeSpan? ExaminationTime { get; set; } // Thời gian khám (ví dụ: 15 phút = 00:15:00)
    }
}
