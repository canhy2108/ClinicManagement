using System;
using System.Collections.Generic;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.DTOs
{
    public class ExaminationPrintDto
    {
        public string ExaminationCode { get; set; } = string.Empty;
        public DateTime ExaminationDate { get; set; }
        public Patient Patient { get; set; } = null!;
        public Doctor Doctor { get; set; } = null!;
        public string Symptoms { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public decimal ExaminationFee { get; set; }
        public List<PrescriptionPrintDto> Prescriptions { get; set; } = new();
    }

    // Extension methods for ExaminationPrintDto
    public static class ExaminationPrintDtoExtensions
    {
        public static ExaminationPrintDto ToExaminationPrintDto(this Examination examination)
        {
            return new ExaminationPrintDto
            {
                ExaminationCode = examination.ExaminationCode,
                ExaminationDate = examination.ExaminationDate,
                Patient = examination.Patient,
                Doctor = examination.Doctor,
                Symptoms = examination.Symptoms,
                Diagnosis = examination.Diagnosis,
                Notes = examination.Notes,
                ExaminationFee = examination.ExaminationFee,
                Prescriptions = examination.Prescriptions?.ToPrescriptionPrintDtos() ?? new List<PrescriptionPrintDto>()
            };
        }

        public static ExaminationPrintDto ToExaminationPrintDtoWithPatientDoctorInfo(
            this Examination examination,
            Patient patient,
            Doctor doctor)
        {
            return new ExaminationPrintDto
            {
                ExaminationCode = examination.ExaminationCode,
                ExaminationDate = examination.ExaminationDate,
                Patient = patient,
                Doctor = doctor,
                Symptoms = examination.Symptoms,
                Diagnosis = examination.Diagnosis,
                Notes = examination.Notes,
                ExaminationFee = examination.ExaminationFee,
                Prescriptions = examination.Prescriptions?.ToPrescriptionPrintDtos() ?? new List<PrescriptionPrintDto>()
            };
        }
    }
}