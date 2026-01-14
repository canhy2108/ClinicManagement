using ClinicManagement.Entities;

namespace ClinicManagement.Business.DTOs
{
    public class PrescriptionListDto
    {
        public int PrescriptionId { get; set; }
        public int MedicineId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string MedicineCode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string UsageInstructions { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }

    public class PrescriptionPrintDto : PrescriptionListDto
    {
        internal string medicineName;

        public string UsageInstructions { get; set; } = string.Empty;
        public string Unit { get; internal set; }
    }

    // Extension methods for Prescription DTO mapping
    public static class PrescriptionDtoExtensions
    {
        public static PrescriptionListDto ToPrescriptionListDto(this Prescription prescription)
        {
            return new PrescriptionListDto
            {
                PrescriptionId = prescription.PrescriptionId,
                MedicineName = prescription.Medicine?.Name ?? string.Empty,
                MedicineCode = prescription.Medicine?.MedicineCode ?? string.Empty,
                Quantity = prescription.Quantity,
                Dosage = prescription.Dosage,
                UnitPrice = prescription.UnitPrice
            };
        }

        public static PrescriptionPrintDto ToPrescriptionPrintDto(this Prescription prescription)
        {
            return new PrescriptionPrintDto
            {
                PrescriptionId = prescription.PrescriptionId,
                MedicineName = prescription.Medicine?.Name ?? string.Empty,
                MedicineCode = prescription.Medicine?.MedicineCode ?? string.Empty,
                Quantity = prescription.Quantity,
                Dosage = prescription.Dosage,
                UnitPrice = prescription.UnitPrice,
                UsageInstructions = prescription.UsageInstructions
            };
        }

        public static List<PrescriptionListDto> ToPrescriptionListDtos(this IEnumerable<Prescription> prescriptions)
        {
            return prescriptions.Select(p => p.ToPrescriptionListDto()).ToList();
        }

        public static List<PrescriptionPrintDto> ToPrescriptionPrintDtos(this IEnumerable<Prescription> prescriptions)
        {
            return prescriptions.Select(p => p.ToPrescriptionPrintDto()).ToList();
        }
    }
}