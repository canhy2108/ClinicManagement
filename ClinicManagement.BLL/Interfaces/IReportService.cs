// ClinicManagement.Business/Interfaces/IReportService.cs
using ClinicManagement.Business.Common;
using OfficeOpenXml; // EPPlus
using QuestPDF.Fluent; // PDF

namespace ClinicManagement.Business.Interfaces
{
    public interface IReportService
    {
        #region Thống kê lượt khám (BẮT BUỘC)
        Task<Result<DailyExaminationReportDto>> GetDailyExaminationReportAsync(DateTime date);
        Task<Result<ExaminationStatsDto>> GetExaminationStatsByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "day"); // day, month, year

        #endregion

        #region Doanh thu & Tài chính
        Task<Result<RevenueReportDto>> GetRevenueReportAsync(DateTime fromDate, DateTime toDate, string groupBy = "day");
        Task<Result<IEnumerable<DoctorRevenueDto>>> GetDoctorRevenueStatsAsync(DateTime fromDate, DateTime toDate);

        #endregion

        #region Kho thuốc
        Task<Result<StockReportDto>> GetStockReportAsync();
        Task<Result<TopMedicineReportDto>> GetTopMedicineReportAsync(DateTime fromDate, DateTime toDate);

        #endregion

        #region Bệnh nhân & Bác sĩ
        Task<Result<PatientStatsDto>> GetPatientStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task<Result<DoctorStatsDto>> GetDoctorStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null);

        #endregion

        #region Xuất báo cáo (Excel, PDF)
        Task<Result<byte[]>> ExportDailyExaminationExcelAsync(DateTime date);
        Task<Result<byte[]>> ExportRevenueExcelAsync(DateTime fromDate, DateTime toDate);
        Task<Result<byte[]>> ExportStockExcelAsync();
        Task<Result<byte[]>> ExportExaminationPdfAsync(int examinationId);
        Task<Result<byte[]>> ExportComprehensiveReportPdfAsync(DateTime fromDate, DateTime toDate);

        #endregion

        #region Dashboard (Biểu đồ nhanh)
        Task<Result<DashboardDto>> GetDashboardDataAsync();

        #endregion
    }

    // DTOs cho báo cáo (tách biệt Entity để tối ưu)
    public class DailyExaminationReportDto
    {
        public DateTime Date { get; set; }
        public int ExaminationCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public int NewPatients { get; set; }
        public List<TopDoctorDto> TopDoctors { get; set; } = new();
        public List<TopDiagnosisDto> TopDiagnoses { get; set; } = new();
    }

    public class TopDiagnosisDto { public string Diagnosis { get; set; } = ""; public int Count { get; set; } }

    public class ExaminationStatsDto
    {
        public Dictionary<DateTime, int> Counts { get; set; } = new();
        public decimal TotalRevenue { get; set; }
        public int TotalExaminations { get; set; }
    }

    public class RevenueReportDto
    {
        public Dictionary<DateTime, decimal> Revenues { get; set; } = new();
        public decimal GrandTotal { get; set; }
    }


    public class StockReportDto
    {
        public int LowStockCount { get; set; }
        public int NearExpiryCount { get; set; }
        public int ExpiredCount { get; set; }
        public List<MedicineStockDto> LowStockMedicines { get; set; } = new();
        public List<MedicineStockDto> NearExpiryMedicines { get; set; } = new();
    }

    public class MedicineStockDto { public string Name { get; set; } = ""; public string Code { get; set; } = ""; public int Stock { get; set; } public int MinStock { get; set; } public DateTime? ExpiryDate { get; set; } }

    public class TopMedicineReportDto
    {
        public List<TopMedicineDto> TopPrescribed { get; set; } = new();
        public List<TopMedicineDto> TopRevenue { get; set; } = new();
    }

    public class TopMedicineDto { public string Name { get; set; } = ""; public int Quantity { get; set; } public decimal Revenue { get; set; } }

    public class PatientStatsDto
    {
        public Dictionary<string, int> GenderStats { get; set; } = new();
        public Dictionary<string, int> NewPatientsByMonth { get; set; } = new();
    }

    public class DashboardDto
    {
        public int TodayExaminations { get; set; }
        public decimal TodayRevenue { get; set; }
        public int LowStockAlerts { get; set; }
        public int NearExpiryAlerts { get; set; }
        public List<ChartData> ExaminationChart { get; set; } = new(); // 7 ngày gần nhất
    }

    public class ChartData { public DateTime Date { get; set; } public int Value { get; set; } }
}