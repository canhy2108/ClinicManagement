using System;
using System.Collections.Generic;
using System.Linq;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.DTOs
{
    public class DashboardDto
    {
        public int TodayExaminations { get; set; }
        public decimal TodayRevenue { get; set; }
        public int LowStockAlerts { get; set; }
        public int NearExpiryAlerts { get; set; }
        public List<ChartPointDto> Last7DaysExaminations { get; set; } = new();
    }

    public class ChartPointDto
    {
        public string DateLabel { get; set; } = string.Empty;
        public int Value { get; set; }
    }

    public class DailyReportDto
    {
        public DateTime Date { get; set; }
        public int Examinations { get; set; }
        public decimal Revenue { get; set; }
        public int NewPatients { get; set; }
    }

    public class StockAlertDto
    {
        public string MedicineName { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public static class ReportDtoExtensions
    {
        public static StockAlertDto ToStockAlertDto(this Medicine medicine)
        {
            return new StockAlertDto
            {
                MedicineName = medicine.Name,
                Code = medicine.MedicineCode,
                CurrentStock = medicine.CurrentStock,
                ExpiryDate = medicine.ExpiryDate
            };
        }

        public static List<StockAlertDto> ToStockAlertDtos(this IEnumerable<Medicine> medicines)
        {
            return medicines.Select(m => m.ToStockAlertDto()).ToList();
        }

        public static ChartPointDto ToChartPointDto(DateTime date, int value)
        {
            return new ChartPointDto
            {
                DateLabel = date.ToString("dd/MM"),
                Value = value
            };
        }
    }
}