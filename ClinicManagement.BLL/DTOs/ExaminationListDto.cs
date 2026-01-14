using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Interfaces;

public class ExaminationListDto
{
    public int ExaminationId { get; set; }
    public string ExaminationCode { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;      // Thêm
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;       // Thêm
    public DateTime ExaminationDate { get; set; }
    public string Symptoms { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public decimal ExaminationFee { get; set; }
    public int PrescriptionCount { get; set; }

    public List<PrescriptionListDto> Prescriptions { get; set; } = new List<PrescriptionListDto>();
}