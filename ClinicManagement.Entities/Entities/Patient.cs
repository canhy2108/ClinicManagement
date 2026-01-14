using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Entities
{
    public class Patient : PersonBase
    {
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Mã bệnh nhân là bắt buộc")]
        [StringLength(20)]
        public string PatientCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ngày sinh là bắt buộc")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Giới tính là bắt buộc")]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(15)]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(10)]
        public string BloodType { get; set; } = string.Empty;

        [StringLength(500)]
        public string AllergyInfo { get; set; } = string.Empty;

        [StringLength(1000)]
        public string MedicalHistory { get; set; } = string.Empty;

        public ICollection<Examination> Examinations { get; set; } = new List<Examination>();
    }
}
