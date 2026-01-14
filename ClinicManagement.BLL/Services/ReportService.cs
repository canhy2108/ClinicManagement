using System.ComponentModel;
using System.Drawing;
using System.Reflection.Metadata;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.UnitOfWork;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ClinicManagement.Business.Services
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IExaminationService _examService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly IMedicineService _medicineService;

        public ReportService(
            IUnitOfWork unitOfWork,
            IExaminationService examService,
            IPatientService patientService,
            IDoctorService doctorService,
            IMedicineService medicineService)
        {
            _unitOfWork = unitOfWork;
            _examService = examService;
            _patientService = patientService;
            _doctorService = doctorService;
            _medicineService = medicineService;

            // EPPlus license context (free cho non-commercial)
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        }

        #region Thống kê lượt khám (Bắt buộc)

        public async Task<Result<DailyExaminationReportDto>> GetDailyExaminationReportAsync(DateTime date)
        {
            var countResult = await _examService.GetExaminationCountByDateAsync(date);
            if (!countResult.IsSuccess) return Result<DailyExaminationReportDto>.Fail(countResult.Message);

            var revenueResult = await _examService.GetRevenueByPeriodAsync(date, date, "day");
            var revenue = revenueResult.Data?.Values.FirstOrDefault() ?? 0;

            var topDoctors = await _unitOfWork.Examinations.Query()
                .Where(e => e.ExaminationDate.Date == date.Date)
                .GroupBy(e => e.Doctor)
                .Select(g => new TopDoctorDto { FullName = g.Key.FullName, ExaminationCount = g.Count() })
                .OrderByDescending(x => x.ExaminationCount)
                .Take(5)
                .ToListAsync();

            var topDiagnoses = await _unitOfWork.Examinations.Query()
                .Where(e => e.ExaminationDate.Date == date.Date)
                .GroupBy(e => e.Diagnosis)
                .Select(g => new TopDiagnosisDto { Diagnosis = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToListAsync();

            var newPatients = await _unitOfWork.Patients.Query()
                .CountAsync(p => p.CreatedAt.Date == date.Date);

            return Result<DailyExaminationReportDto>.Success(new DailyExaminationReportDto
            {
                Date = date,
                ExaminationCount = countResult.Data!,
                TotalRevenue = revenue,
                NewPatients = newPatients,
                TopDoctors = topDoctors,
                TopDiagnoses = topDiagnoses
            });
        }

        public async Task<Result<ExaminationStatsDto>> GetExaminationStatsByPeriodAsync(DateTime fromDate, DateTime toDate, string groupBy)
        {
            var statsResult = await _examService.GetExaminationCountByPeriodAsync(fromDate, toDate, groupBy);
            var revenueResult = await _examService.GetRevenueByPeriodAsync(fromDate, toDate, groupBy);

            if (!statsResult.IsSuccess || !revenueResult.IsSuccess)
                return Result<ExaminationStatsDto>.Fail("Lỗi lấy thống kê");

            var totalExams = statsResult.Data!.Values.Sum();
            var totalRevenue = revenueResult.Data!.Values.Sum();

            return Result<ExaminationStatsDto>.Success(new ExaminationStatsDto
            {
                Counts = statsResult.Data!,
                TotalRevenue = totalRevenue,
                TotalExaminations = totalExams
            });
        }

        #endregion

        #region Doanh thu

        public async Task<Result<RevenueReportDto>> GetRevenueReportAsync(DateTime fromDate, DateTime toDate, string groupBy)
        {
            var revenueResult = await _examService.GetRevenueByPeriodAsync(fromDate, toDate, groupBy);
            if (!revenueResult.IsSuccess) return Result<RevenueReportDto>.Fail(revenueResult.Message);

            return Result<RevenueReportDto>.Success(new RevenueReportDto
            {
                Revenues = revenueResult.Data!,
                GrandTotal = revenueResult.Data.Values.Sum()
            });
        }

        public async Task<Result<IEnumerable<DoctorRevenueDto>>> GetDoctorRevenueStatsAsync(DateTime fromDate, DateTime toDate)
        {
            var topDoctorsResult = await _doctorService.GetTopBusyDoctorsAsync(fromDate, toDate);
            if (!topDoctorsResult.IsSuccess) return Result<IEnumerable<DoctorRevenueDto>>.Fail(topDoctorsResult.Message);

            var exams = await _unitOfWork.Examinations.GetByDateRangeAsync(fromDate, toDate, true);

            var doctorRevenues = exams
                .GroupBy(e => e.Doctor)
                .Select(g => new DoctorRevenueDto
                {
                    FullName = g.Key.FullName,
                    TotalRevenue = g.Sum(e => e.ExaminationFee),
                    ExaminationCount = g.Count()
                })
                .OrderByDescending(x => x.TotalRevenue)
                .Take(10)
                .ToList();

            return Result<IEnumerable<DoctorRevenueDto>>.Success(doctorRevenues);
        }

        #endregion

        #region Kho thuốc

        public async Task<Result<StockReportDto>> GetStockReportAsync()
        {
            var lowStock = await _medicineService.GetLowStockMedicinesAsync();
            var nearExpiry = await _medicineService.GetNearExpiryMedicinesAsync();
            var expired = await _medicineService.GetExpiredMedicinesAsync();

            return Result<StockReportDto>.Success(new StockReportDto
            {
                LowStockCount = lowStock.Data!.Count(),
                NearExpiryCount = nearExpiry.Data!.Count(),
                ExpiredCount = expired.Data!.Count(),
                LowStockMedicines = lowStock.Data.Select(m => new MedicineStockDto
                {
                    Name = m.Name,
                    Code = m.MedicineCode,
                    Stock = m.CurrentStock,
                    MinStock = (int)m.MinimumStock
                }).ToList(),
                NearExpiryMedicines = nearExpiry.Data.Select(m => new MedicineStockDto
                {
                    Name = m.Name,
                    Code = m.MedicineCode,
                    Stock = m.CurrentStock,
                    ExpiryDate = m.ExpiryDate
                }).ToList()
            });
        }

        public async Task<Result<TopMedicineReportDto>> GetTopMedicineReportAsync(DateTime fromDate, DateTime toDate)
        {
            var topPrescribed = await _medicineService.GetTopPrescribedMedicinesAsync(fromDate, toDate);
            var topRevenue = await _medicineService.GetTopRevenueMedicinesAsync(fromDate, toDate);

            return Result<TopMedicineReportDto>.Success(new TopMedicineReportDto
            {
                TopPrescribed = topPrescribed.Data!.Select(t => new TopMedicineDto
                {
                    Name = t.Medicine.Name,
                    Quantity = t.PrescriptionCount,
                    Revenue = 0
                }).ToList(),
                TopRevenue = topRevenue.Data!.Select(t => new TopMedicineDto
                {
                    Name = t.Medicine.Name,
                    Quantity = 0,
                    Revenue = t.TotalRevenue
                }).ToList()
            });
        }

        #endregion

        #region Xuất Excel (EPPlus)

        public async Task<Result<byte[]>> ExportDailyExaminationExcelAsync(DateTime date)
        {
            var report = await GetDailyExaminationReportAsync(date);
            if (!report.IsSuccess) return Result<byte[]>.Fail(report.Message);

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Báo cáo lượt khám");

            // Header
            ws.Cells[1, 1].Value = $"BÁO CÁO LƯỢT KHÁM NGÀY {date:dd/MM/yyyy}";
            ws.Cells[1, 1, 1, 6].Merge = true;
            ws.Cells[1, 1].Style.Font.Size = 16;
            ws.Cells[1, 1].Style.Font.Bold = true;
            ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // Thống kê tổng
            ws.Cells[3, 1].Value = "Tổng lượt khám:";
            ws.Cells[3, 2].Value = report.Data!.ExaminationCount;
            ws.Cells[3, 4].Value = "Doanh thu:";
            ws.Cells[3, 5].Value = $"{report.Data.TotalRevenue:N0} VNĐ";

            // Top bác sĩ
            ws.Cells[5, 1].Value = "Top bác sĩ";
            ws.Cells[5, 1, 5, 3].Merge = true;
            ws.Cells[5, 1].Style.Font.Bold = true;
            for (int i = 0; i < report.Data.TopDoctors.Count; i++)
            {
                ws.Cells[6 + i, 1].Value = report.Data.TopDoctors[i].FullName;
                ws.Cells[6 + i, 2].Value = report.Data.TopDoctors[i].ExaminationCount;
            }

            // Auto fit
            ws.Cells.AutoFitColumns();

            var bytes = await package.GetAsByteArrayAsync();
            return Result<byte[]>.Success(bytes, $"Báo cáo lượt khám {date:ddMMyyyy}.xlsx");
        }

        public async Task<Result<byte[]>> ExportRevenueExcelAsync(DateTime fromDate, DateTime toDate)
        {
            var revenueReport = await GetRevenueReportAsync(fromDate, toDate, "day");
            if (!revenueReport.IsSuccess) return Result<byte[]>.Fail(revenueReport.Message);

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Doanh thu");

            ws.Cells[1, 1].Value = $"BÁO CÁO DOANH THU {fromDate:dd/MM} - {toDate:dd/MM}";
            ws.Cells[1, 1, 1, 3].Merge = true;
            ws.Cells[1, 1].Style.Font.Bold = true;

            ws.Cells[3, 1].Value = "Ngày";
            ws.Cells[3, 2].Value = "Doanh thu";
            ws.Cells[3, 3].Value = "Lượt khám";

            int row = 4;
            foreach (var kvp in revenueReport.Data!.Revenues)
            {
                ws.Cells[row, 1].Value = kvp.Key.ToString("dd/MM/yyyy");
                ws.Cells[row, 2].Value = kvp.Value;
                ws.Cells[row, 3].Value = await _unitOfWork.Examinations.GetExaminationCountByDateAsync(kvp.Key);
                row++;
            }

            ws.Cells[row + 1, 2].Value = revenueReport.Data.GrandTotal;
            ws.Cells[row + 1, 2].Style.Font.Bold = true;

            ws.Cells.AutoFitColumns();
            var bytes = await package.GetAsByteArrayAsync();
            return Result<byte[]>.Success(bytes);
        }

        public async Task<Result<byte[]>> ExportStockExcelAsync()
        {
            var stockReport = await GetStockReportAsync();
            if (!stockReport.IsSuccess) return Result<byte[]>.Fail(stockReport.Message);

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Tồn kho");

            // Low stock sheet
            ws.Cells[1, 1].Value = "THUỐC TỒN THẤP";
            ws.Cells[3, 1].Value = "Mã thuốc"; ws.Cells[3, 2].Value = "Tên thuốc"; ws.Cells[3, 3].Value = "Tồn kho"; ws.Cells[3, 4].Value = "Tối thiểu";

            int row = 4;
            foreach (var item in stockReport.Data!.LowStockMedicines)
            {
                ws.Cells[row, 1].Value = item.Code;
                ws.Cells[row, 2].Value = item.Name;
                ws.Cells[row, 3].Value = item.Stock;
                ws.Cells[row, 4].Value = item.MinStock;
                if (item.Stock < item.MinStock) ws.Cells[row, 3, row, 4].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[row, 3, row, 4].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Orange);
                row++;
            }

            ws.Cells.AutoFitColumns();
            var bytes = await package.GetAsByteArrayAsync();
            return Result<byte[]>.Success(bytes);
        }

        #endregion

        #region Xuất PDF (QuestPDF)

        public async Task<Result<byte[]>> ExportExaminationPdfAsync(int examinationId)
        {
            var printDtoResult = await _examService.GetExaminationForPrintAsync(examinationId);
            if (!printDtoResult.IsSuccess) return Result<byte[]>.Fail(printDtoResult.Message);

            var printDto = printDtoResult.Data!;

            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text("PHIẾU KHÁM BỆNH")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content().Column(column =>
                    {
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text($"Mã phiếu: {printDto.ExaminationCode}");
                            row.RelativeItem().Text($"Ngày khám: {printDto.ExaminationDate:dd/MM/yyyy HH:mm}");
                        });

                        column.Item().PaddingVertical(10).Text($"Bệnh nhân: {printDto.Patient.FullName}")
                            .SemiBold().FontSize(14);

                        column.Item().PaddingVertical(5).Text($"Triệu chứng: {printDto.Symptoms}");
                        column.Item().Text($"Chẩn đoán: {printDto.Diagnosis}");
                        column.Item().Text($"Ghi chú: {printDto.Notes}");

                        column.Item().PaddingTop(20).Text("ĐƠN THUỐC:").SemiBold().FontSize(16);

                        foreach (var pres in printDto.Prescriptions)
                        {
                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Text($"- {pres.MedicineName} ({pres.Quantity} {pres.Unit})");
                                row.RelativeItem().Text($"Liều: {pres.Dosage} - {pres.UsageInstructions}");
                            });
                        }

                        column.Item().PaddingTop(20).AlignRight().Text($"Phí khám: {printDto.ExaminationFee:N0} VNĐ")
                            .SemiBold().FontSize(14);
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });

            var bytes = document.GeneratePdf();
            return Result<byte[]>.Success(bytes, $"PhieuKham_{printDto.ExaminationCode}.pdf");
        }

        #endregion

        #region Dashboard

        public async Task<Result<DashboardDto>> GetDashboardDataAsync()
        {
            var today = DateTime.Today;
            var todayCount = await _examService.GetExaminationCountByDateAsync(today);
            var todayRevenue = await _examService.GetRevenueByPeriodAsync(today, today, "day");

            var lowStockAlerts = (await _medicineService.GetLowStockMedicinesAsync()).Data?.Count() ?? 0;
            var nearExpiryAlerts = (await _medicineService.GetNearExpiryMedicinesAsync()).Data?.Count() ?? 0;

            // Chart 7 ngày gần nhất
            var chartData = new List<ChartData>();
            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                var count = await _examService.GetExaminationCountByDateAsync(date);
                chartData.Add(new ChartData
                {
                    Date = date,
                    Value = count.IsSuccess ? count.Data : 0
                });
            }

            return Result<DashboardDto>.Success(new DashboardDto
            {
                TodayExaminations = todayCount.IsSuccess ? todayCount.Data : 0,
                TodayRevenue = todayRevenue.Data?.Values.FirstOrDefault() ?? 0,
                LowStockAlerts = lowStockAlerts,
                NearExpiryAlerts = nearExpiryAlerts,
                ExaminationChart = chartData
            });
        }

        #endregion

        // Các method khác gọi service tương ứng (PatientStats, DoctorStats...)
        public async Task<Result<PatientStatsDto>> GetPatientStatisticsAsync(DateTime? fromDate, DateTime? toDate) =>
            Result<PatientStatsDto>.Success(new PatientStatsDto()); // Implement tương tự

        public async Task<Result<DoctorStatsDto>> GetDoctorStatisticsAsync(DateTime? fromDate, DateTime? toDate) =>
            Result<DoctorStatsDto>.Success(new DoctorStatsDto()); // Implement tương tự

        public async Task<Result<byte[]>> ExportComprehensiveReportPdfAsync(DateTime fromDate, DateTime toDate) =>
            Result<byte[]>.Success(new byte[0], "Chưa implement báo cáo tổng hợp PDF");
    }
}