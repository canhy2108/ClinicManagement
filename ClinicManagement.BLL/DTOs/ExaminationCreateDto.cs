using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.DTOs
{
    public class ExaminationCreateDto
    {
        [Required(ErrorMessage = "Vui lòng chọn bệnh nhân")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bệnh nhân hợp lệ")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn bác sĩ")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bác sĩ hợp lệ")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Ngày khám là bắt buộc")]
        public DateTime ExaminationDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Triệu chứng là bắt buộc")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Triệu chứng phải từ 5 đến 1000 ký tự")]
        public string Symptoms { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chẩn đoán là bắt buộc")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Chẩn đoán phải từ 5 đến 1000 ký tự")]
        public string Diagnosis { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Ghi chú không quá 1000 ký tự")]
        public string Notes { get; set; } = string.Empty;

        [Range(0, 1000000, ErrorMessage = "Phí khám phải từ 0 đến 1.000.000")]
        public decimal ExaminationFee { get; set; } = 0;

        public List<PrescriptionCreateDto> Prescriptions { get; set; } = new();
    }

    public class PrescriptionCreateDto
    {
        [Required(ErrorMessage = "Vui lòng chọn thuốc")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn thuốc hợp lệ")]
        public int MedicineId { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc")]
        [Range(1, 1000, ErrorMessage = "Số lượng phải từ 1 đến 1000")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Liều dùng là bắt buộc")]
        [StringLength(500, ErrorMessage = "Liều dùng không quá 500 ký tự")]
        public string Dosage { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Hướng dẫn sử dụng không quá 1000 ký tự")]
        public string UsageInstructions { get; set; } = string.Empty;
    }

    public class ExaminationUpdateDto
    {
        [Required(ErrorMessage = "Triệu chứng là bắt buộc")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Triệu chứng phải từ 5 đến 1000 ký tự")]
        public string Symptoms { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chẩn đoán là bắt buộc")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Chẩn đoán phải từ 5 đến 1000 ký tự")]
        public string Diagnosis { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Ghi chú không quá 1000 ký tự")]
        public string Notes { get; set; } = string.Empty;

        [Range(0, 1000000, ErrorMessage = "Phí khám phải từ 0 đến 1.000.000")]
        public decimal ExaminationFee { get; set; }
    }

    public static class ExaminationDtoExtensions
    {
        public static Examination ToEntity(this ExaminationCreateDto dto)
        {
            return new Examination
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                ExaminationDate = dto.ExaminationDate,
                Symptoms = dto.Symptoms,
                Diagnosis = dto.Diagnosis,
                Notes = dto.Notes,
                ExaminationFee = dto.ExaminationFee,
                CreatedAt = DateTime.Now
            };
        }

        public static Prescription ToEntity(this PrescriptionCreateDto dto, int examinationId)
        {
            return new Prescription
            {
                ExaminationId = examinationId,
                MedicineId = dto.MedicineId,
                Quantity = dto.Quantity,
                Dosage = dto.Dosage,
                UsageInstructions = dto.UsageInstructions,
                CreatedAt = DateTime.Now
            };
        }

        public static List<Prescription> ToEntities(this IEnumerable<PrescriptionCreateDto> dtos, int examinationId)
        {
            return dtos.Select(d => d.ToEntity(examinationId)).ToList();
        }

        public static ExaminationListDto ToListDto(this Examination examination)
        {
            return new ExaminationListDto
            {
                ExaminationId = examination.ExaminationId,
                ExaminationCode = examination.ExaminationCode,
                ExaminationDate = examination.ExaminationDate,
                PatientName = examination.Patient?.FullName ?? string.Empty,
                DoctorName = examination.Doctor?.FullName ?? string.Empty,
                Symptoms = examination.Symptoms,
                Diagnosis = examination.Diagnosis,
                ExaminationFee = examination.ExaminationFee
            };
        }

        public static ExaminationCreateDto ToExaminationCreateDto(this Examination examination)
        {
            return new ExaminationCreateDto
            {
                PatientId = examination.PatientId,
                DoctorId = examination.DoctorId,
                ExaminationDate = examination.ExaminationDate,
                Symptoms = examination.Symptoms,
                Diagnosis = examination.Diagnosis,
                Notes = examination.Notes,
                ExaminationFee = examination.ExaminationFee,
                Prescriptions = examination.Prescriptions?.Select(p => new PrescriptionCreateDto
                {
                    MedicineId = p.MedicineId,
                    Quantity = p.Quantity,
                    Dosage = p.Dosage,
                    UsageInstructions = p.UsageInstructions
                }).ToList() ?? new List<PrescriptionCreateDto>()
            };
        }

        public static Examination UpdateFromDto(this Examination examination, ExaminationUpdateDto dto)
        {
            examination.Symptoms = dto.Symptoms;
            examination.Diagnosis = dto.Diagnosis;
            examination.Notes = dto.Notes;
            examination.ExaminationFee = dto.ExaminationFee;
            examination.UpdatedAt = DateTime.Now;

            return examination;
        }
    }
}