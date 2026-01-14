using System.ComponentModel.DataAnnotations;
using ClinicManagement.Entities;

namespace ClinicManagement.Entities
{
    public class Doctor : PersonBase
    {
        public int DoctorId { get; set; }

        [Required]
        [StringLength(20)]
        public string DoctorCode { get; set; } = null!;

        [Required(ErrorMessage = "Chuyên khoa là bắt buộc")]
        [StringLength(100)]
        public string Specialty { get; set; } = string.Empty;

        [StringLength(100)]
        //public string Degree { get; set; } = string.Empty;

        //[Range(0, 50, ErrorMessage = "Số năm kinh nghiệm phải từ 0 đến 50")]
        //public int YearsOfExperience { get; set; }

        //[Required(ErrorMessage = "Số chứng chỉ hành nghề là bắt buộc")]
        //[StringLength(50)]
        //public string LicenseNumber { get; set; } = string.Empty;

        public ICollection<Examination> Examinations { get; set; } = new List<Examination>();
        public User? UserAccount { get; set; }
        //public string Qualification { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Notes { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        //public string? IdentityNumber { get; set; }
        public string? UpdatedBy { get; set; }
        public  bool? IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
    }
}
