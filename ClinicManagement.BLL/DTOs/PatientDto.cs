using System;
using System.ComponentModel.DataAnnotations;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.DTOs
{
    public class PatientCreateDto
    {
        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên phải từ 2 đến 100 ký tự")]
        public string FullName { get; set; } = string.Empty;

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
    }

    public class PatientUpdateDto : PatientCreateDto
    {
        [Required(ErrorMessage = "Mã bệnh nhân là bắt buộc")]
        public int PatientId { get; set; }
    }

    public class PatientListDto
    {
        public int PatientId { get; set; }
        public string PatientCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public int ExaminationCount { get; set; }
        public DateTime? LastVisit { get; set; }
        public bool IsActive { get; set; }
    }

    public class PatientDetailDto : PatientUpdateDto
    {
        public string PatientCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int TotalExaminations { get; set; }
        public decimal TotalSpent { get; set; }
        public bool IsActive { get; set; }
    }

    public static class PatientDtoExtensions
    {
        public static Patient ToEntity(this PatientCreateDto dto)
        {
            return new Patient
            {
                FullName = dto.FullName.Trim(),
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender.Trim(),
                Address = dto.Address?.Trim() ?? string.Empty,
                Phone = dto.Phone?.Trim() ?? string.Empty,
                Email = dto.Email?.Trim() ?? string.Empty,
                BloodType = dto.BloodType?.Trim() ?? string.Empty,
                AllergyInfo = dto.AllergyInfo?.Trim() ?? string.Empty,
                MedicalHistory = dto.MedicalHistory?.Trim() ?? string.Empty,
                IsActive = true
            };
        }

        public static Patient ToEntity(this PatientUpdateDto dto)
        {
            return new Patient
            {
                PatientId = dto.PatientId,
                FullName = dto.FullName.Trim(),
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender.Trim(),
                Address = dto.Address?.Trim() ?? string.Empty,
                Phone = dto.Phone?.Trim() ?? string.Empty,
                Email = dto.Email?.Trim() ?? string.Empty,
                BloodType = dto.BloodType?.Trim() ?? string.Empty,
                AllergyInfo = dto.AllergyInfo?.Trim() ?? string.Empty,
                MedicalHistory = dto.MedicalHistory?.Trim() ?? string.Empty,
                UpdatedAt = DateTime.Now
            };
        }

        public static PatientListDto ToPatientListDto(this Patient patient)
        {
            return new PatientListDto
            {
                PatientId = patient.PatientId,
                PatientCode = patient.PatientCode,
                FullName = patient.FullName,
                Phone = patient.Phone ?? string.Empty,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                ExaminationCount = patient.Examinations?.Count ?? 0,
                LastVisit = patient.Examinations?.Any() == true
                    ? patient.Examinations.Max(e => (DateTime?)e.ExaminationDate)
                    : null,
                IsActive = patient.IsActive
            };
        }

        public static PatientDetailDto ToPatientDetailDto(this Patient patient)
        {
            return new PatientDetailDto
            {
                PatientId = patient.PatientId,
                PatientCode = patient.PatientCode,
                FullName = patient.FullName,
                Phone = patient.Phone ?? string.Empty,
                Email = patient.Email ?? string.Empty,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                Address = patient.Address ?? string.Empty,
                BloodType = patient.BloodType ?? string.Empty,
                AllergyInfo = patient.AllergyInfo ?? string.Empty,
                MedicalHistory = patient.MedicalHistory ?? string.Empty,
                CreatedAt = patient.CreatedAt,
                UpdatedAt = patient.UpdatedAt,
                TotalExaminations = patient.Examinations?.Count ?? 0,
                TotalSpent = patient.Examinations?.Sum(e => e.ExaminationFee) ?? 0,
                IsActive = patient.IsActive
            };
        }

        public static List<PatientListDto> ToPatientListDtos(this IEnumerable<Patient> patients)
        {
            return patients.Select(p => p.ToPatientListDto()).ToList();
        }
    }
}