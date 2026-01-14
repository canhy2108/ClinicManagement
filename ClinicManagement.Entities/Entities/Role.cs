using System.ComponentModel.DataAnnotations;
using ClinicManagement.Entities;

namespace ClinicManagement.Entities
{
    public class Role
    {
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Tên vai trò là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên vai trò không được vượt quá 50 ký tự")]
        public string RoleName { get; set; } = string.Empty;

        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        public bool CanManagePatients { get; set; } = false;
        public bool CanManageDoctors { get; set; } = false;
        public bool CanCreateExamination { get; set; } = false;
        public bool CanManageMedicine { get; set; } = false;
        public bool CanViewReports { get; set; } = false;

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
