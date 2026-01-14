using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.DTOs
{
    public class DoctorCreateDto
    {
        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Họ tên từ 5-100 ký tự")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chuyên khoa là bắt buộc")]
        [StringLength(100, ErrorMessage = "Chuyên khoa tối đa 100 ký tự")]
        public string Specialty { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số chứng chỉ hành nghề là bắt buộc")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Số chứng chỉ từ 5-50 ký tự")]
        public string LicenseNumber { get; set; } = string.Empty;

        [Range(0, 50, ErrorMessage = "Số năm kinh nghiệm phải từ 0 đến 50")]
        public int YearsOfExperience { get; set; }

        [StringLength(100, ErrorMessage = "Học vị tối đa 100 ký tự")]
        public string Degree { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Trình độ chuyên môn tối đa 500 ký tự")]
        public string Qualification { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email tối đa 100 ký tự")]
        public string Email { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Địa chỉ tối đa 500 ký tự")]
        public string Address { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự")]
        public string Notes { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // For PersonBase properties
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; } = "Nam";
        public string IdentityNumber { get; set; } = string.Empty;
    }

    public class DoctorUpdateDto : DoctorCreateDto
    {
        [Required]
        public int DoctorId { get; set; }
    }

    public class DoctorListDto
    {
        public int DoctorId { get; set; }
        public string DoctorCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string Degree { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int? ExaminationCount { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? StatusText => IsActive ? "Đang làm việc" : "Tạm nghỉ";
        public string? ExperienceLevel => GetExperienceLevel(YearsOfExperience);
        
        private static string GetExperienceLevel(int years)
        {
            if (years < 2) return "Mới";
            if (years < 5) return "Có kinh nghiệm";
            if (years < 10) return "Nhiều kinh nghiệm";
            return "Chuyên gia";
        }
    }

    public class DoctorDetailDto : DoctorUpdateDto
    {
        public string DoctorCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public int TotalExaminations { get; set; }
        public int TotalPatients { get; set; }
        public decimal TotalRevenue { get; set; }
        public double AverageRating { get; set; }
        public List<ExaminationSimpleDto> RecentExaminations { get; set; } = new();
    }

    public class DoctorFilterDto
    {
        public string? SearchKeyword { get; set; }
        public string? Specialty { get; set; }
        public int? MinYearsOfExperience { get; set; }
        public int? MaxYearsOfExperience { get; set; }
        public bool? IsActive { get; set; }
        public string? SortBy { get; set; } = "FullName";
        public bool SortAscending { get; set; } = true;
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    // Extension methods for mapping between Entity and DTO
    public static class DoctorDtoExtensions
    {
        public static Doctor ToEntity(this DoctorCreateDto dto, string createdBy = "system")
        {
            return new Doctor
            {
                FullName = dto.FullName.Trim(),
                Specialty = dto.Specialty.Trim(),
                //LicenseNumber = dto.LicenseNumber.Trim(),
                //YearsOfExperience = dto.YearsOfExperience,
                //Degree = dto.Degree?.Trim(),
                //Qualification = dto.Qualification?.Trim(),
                Phone = dto.Phone?.Trim(),
                Email = dto.Email?.Trim(),
                Address = dto.Address?.Trim(),
                Notes = dto.Notes?.Trim(),
                IsActive = dto.IsActive,
                CreatedAt = DateTime.Now,
                CreatedBy = createdBy,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                //IdentityNumber = dto.IdentityNumber?.Trim()
            };
        }

        public static void UpdateEntity(this DoctorUpdateDto dto, Doctor entity, string updatedBy = "system")
        {
            entity.FullName = dto.FullName.Trim();
            entity.Specialty = dto.Specialty.Trim();
            //entity.LicenseNumber = dto.LicenseNumber.Trim();
            //entity.YearsOfExperience = dto.YearsOfExperience;
            //entity.Degree = dto.Degree?.Trim();
            //entity.Qualification = dto.Qualification?.Trim();
            entity.Phone = dto.Phone?.Trim();
            entity.Email = dto.Email?.Trim();
            entity.Address = dto.Address?.Trim();
            entity.Notes = dto.Notes?.Trim();
            entity.IsActive = dto.IsActive;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = updatedBy;
            entity.DateOfBirth = dto.DateOfBirth;
            entity.Gender = dto.Gender;
            //entity.IdentityNumber = dto.IdentityNumber?.Trim();
        }

        public static DoctorListDto ToDoctorListDto(this Doctor entity)
        {
            return new DoctorListDto
            {
                DoctorId = entity.DoctorId,
                DoctorCode = entity.DoctorCode,
                FullName = entity.FullName,
                Specialty = entity.Specialty,
                //Degree = entity.Degree,
                //YearsOfExperience = entity.YearsOfExperience,
                Phone = entity.Phone,
                Email = entity.Email,
                IsActive = entity.IsActive,
                ExaminationCount = entity.Examinations?.Count ?? 0,
                CreatedAt = entity.CreatedAt
            };
        }

        public static DoctorDetailDto ToDoctorDetailDto(this Doctor entity)
        {
            var dto = new DoctorDetailDto
            {
                DoctorId = entity.DoctorId,
                DoctorCode = entity.DoctorCode,
                FullName = entity.FullName,
                Specialty = entity.Specialty,
                //LicenseNumber = entity.LicenseNumber,
                //YearsOfExperience = entity.YearsOfExperience,
                //Degree = entity.Degree,
                //Qualification = entity.Qualification,
                Phone = entity.Phone,
                Email = entity.Email,
                Address = entity.Address,
                Notes = entity.Notes,
                IsActive = entity.IsActive,
                DateOfBirth = entity.DateOfBirth,
                Gender = entity.Gender,
                //IdentityNumber = entity.IdentityNumber,
                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy,
                TotalExaminations = entity.Examinations?.Count ?? 0,
                TotalPatients = entity.Examinations?.Select(e => e.PatientId).Distinct().Count() ?? 0,
                TotalRevenue = entity.Examinations?.Sum(e => e.ExaminationFee) ?? 0
            };

            // Tính AverageRating an toàn
            if (entity.Examinations != null && entity.Examinations.Any())
            {
                var ratings = new List<decimal>();

                foreach (var exam in entity.Examinations)
                {
                    // Rating là decimal? theo định nghĩa trong Examination entity
                    if (exam.Rating.HasValue && exam.Rating.Value > 0)
                    {
                        ratings.Add(exam.Rating.Value);
                    }
                }

                if (ratings.Count > 0)
                {
                    // Tính trung bình và chuyển sang double để lưu trong DTO
                    dto.AverageRating = (double)Math.Round(ratings.Average(), 1);
                }
                else
                {
                    dto.AverageRating = 0;
                }
            }
            else
            {
                dto.AverageRating = 0;
            }

            // Thêm recent examinations
            dto.RecentExaminations = entity.Examinations?
                .OrderByDescending(e => e.ExaminationDate)
                .Take(5)
                .Select(e => new ExaminationSimpleDto
                {
                    ExaminationId = e.ExaminationId,
                    ExaminationDate = e.ExaminationDate,
                    PatientName = e.Patient?.FullName ?? "N/A",
                    Diagnosis = e.Diagnosis ?? "",
                    ExaminationFee = e.ExaminationFee,
                    Rating = ConvertRatingToInt(e.Rating)
                })
                .ToList() ?? new List<ExaminationSimpleDto>();

            return dto;
        }

        // Helper method để chuyển đổi Rating từ decimal? sang int?
        private static int? ConvertRatingToInt(decimal? rating)
        {
            if (!rating.HasValue || rating.Value <= 0)
                return null;

            try
            {
                // Làm tròn đến số nguyên gần nhất
                return (int)Math.Round(rating.Value);
            }
            catch
            {
                return null;
            }
        }

        public static List<DoctorListDto> ToDoctorListDtos(this IEnumerable<Doctor> entities)
        {
            return entities.Select(e => e.ToDoctorListDto()).ToList();
        }

        public static DoctorFilterDto NormalizeFilter(this DoctorFilterDto filter)
        {
            if (filter == null) return new DoctorFilterDto();

            return new DoctorFilterDto
            {
                SearchKeyword = filter.SearchKeyword?.Trim(),
                Specialty = filter.Specialty?.Trim(),
                MinYearsOfExperience = filter.MinYearsOfExperience,
                MaxYearsOfExperience = filter.MaxYearsOfExperience,
                IsActive = filter.IsActive,
                SortBy = string.IsNullOrWhiteSpace(filter.SortBy) ? "FullName" : filter.SortBy.Trim(),
                SortAscending = filter.SortAscending,
                PageIndex = Math.Max(1, filter.PageIndex),
                PageSize = Math.Clamp(filter.PageSize, 1, 100)
            };
        }
    }

    public class ExaminationSimpleDto
    {
        public int ExaminationId { get; set; }
        public DateTime ExaminationDate { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public decimal ExaminationFee { get; set; }
        public int? Rating { get; set; }
    }
}