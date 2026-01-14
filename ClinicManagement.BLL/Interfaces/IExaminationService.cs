using System.Linq.Expressions;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.Interfaces
{
    public interface IExaminationService
    {
        #region Core Operations (Lập phiếu khám - quan trọng nhất)

        /// <summary>
        /// Lập phiếu khám hoàn chỉnh từ DTO
        /// </summary>
        Task<Result<Examination>> CreateExaminationAsync(ExaminationCreateDto dto, int currentUserId);

        /// <summary>
        /// Cập nhật phiếu khám (chỉ cho phép sửa triệu chứng, chẩn đoán, ghi chú, phí khám)
        /// </summary>
        Task<Result<Examination>> UpdateExaminationAsync(int examinationId, ExaminationUpdateDto dto, int currentUserId);

        /// <summary>
        /// Hủy phiếu khám (rollback kho thuốc nếu đã trừ, chỉ admin hoặc trong ngày)
        /// </summary>
        Task<Result> CancelExaminationAsync(int examinationId, string reason, int currentUserId);

        /// <summary>
        /// Xóa phiếu khám (chỉ dành cho admin, không khuyến khích)
        /// </summary>
        Task<Result> DeleteExaminationAsync(int examinationId, int currentUserId);

        #endregion

        #region Query Operations

        /// <summary>
        /// Lấy phiếu khám chi tiết đầy đủ (patient + doctor + prescriptions + medicine)
        /// </summary>
        Task<Result<Examination>> GetExaminationFullDetailsAsync(int examinationId);

        /// <summary>
        /// Lấy phiếu khám theo mã phiếu (PK00001)
        /// </summary>
        Task<Result<Examination>> GetExaminationByCodeAsync(string examinationCode);

        /// <summary>
        /// Lấy danh sách phiếu khám phân trang + lọc nâng cao
        /// </summary>
        Task<PagedResult<IEnumerable<Examination>>> GetExaminationsPagedAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            string? patientKeyword = null,
            string? doctorKeyword = null,
            string? symptoms = null,
            string? diagnosis = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            decimal? minFee = null,
            decimal? maxFee = null,
            Expression<Func<Examination, object>>? orderBy = null,
            bool ascending = true);

        /// <summary>
        /// Lấy lịch sử khám của bệnh nhân
        /// </summary>
        Task<PagedResult<IEnumerable<Examination>>> GetExaminationsByPatientAsync(
            int patientId,
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize);

        /// <summary>
        /// Lấy lịch sử khám của bác sĩ
        /// </summary>
        Task<PagedResult<IEnumerable<Examination>>> GetExaminationsByDoctorAsync(
            int doctorId,
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize);

        /// <summary>
        /// Kiểm tra bệnh nhân đã khám trong ngày chưa
        /// </summary>
        Task<Result<bool>> HasPatientExaminedTodayAsync(int patientId, DateTime date);

        /// <summary>
        /// Lấy phiếu khám gần nhất của bệnh nhân
        /// </summary>
        Task<Result<Examination>> GetLatestExaminationByPatientAsync(int patientId);

        #endregion

        #region Statistics & Reports (Thống kê lượt khám - BẮT BUỘC)

        /// <summary>
        /// Thống kê lượt khám theo ngày (chức năng bắt buộc)
        /// </summary>
        Task<Result<int>> GetExaminationCountByDateAsync(DateTime date);

        /// <summary>
        /// Thống kê lượt khám theo khoảng thời gian (day/month/year)
        /// </summary>
        Task<Result<Dictionary<DateTime, int>>> GetExaminationCountByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "day"); // day, month, year

        /// <summary>
        /// Thống kê doanh thu khám bệnh theo khoảng thời gian
        /// </summary>
        Task<Result<Dictionary<DateTime, decimal>>> GetRevenueByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "day");

        /// <summary>
        /// Top chẩn đoán phổ biến nhất
        /// </summary>
        Task<Result<IEnumerable<(string Diagnosis, int Count)>>> GetTopDiagnosesAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int topCount = 10);

        /// <summary>
        /// Top triệu chứng phổ biến nhất
        /// </summary>
        Task<Result<IEnumerable<(string Symptom, int Count)>>> GetTopSymptomsAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int topCount = 10);

        /// <summary>
        /// Top bệnh nhân khám nhiều nhất
        /// </summary>
        Task<Result<IEnumerable<(Patient Patient, int Count)>>> GetTopPatientsAsync(
            DateTime fromDate,
            DateTime toDate,
            int topCount = 10);

        /// <summary>
        /// Top bác sĩ khám nhiều nhất
        /// </summary>
        Task<Result<IEnumerable<(Doctor Doctor, int Count)>>> GetTopDoctorsAsync(
            DateTime fromDate,
            DateTime toDate,
            int topCount = 10);

        #endregion

        #region DTO Operations

        /// <summary>
        /// Lấy danh sách phiếu khám dưới dạng DTO phân trang
        /// </summary>
        Task<PagedResult<IEnumerable<ExaminationListDto>>> GetExaminationsPagedWithDtoAsync(
            int pageIndex = 1,
            int pageSize = Constants.DefaultPageSize,
            string? patientKeyword = null,
            string? doctorKeyword = null,
            string? symptoms = null,
            string? diagnosis = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            decimal? minFee = null,
            decimal? maxFee = null,
            Expression<Func<Examination, object>>? orderBy = null,
            bool ascending = true);

        /// <summary>
        /// Lấy phiếu khám chi tiết dưới dạng DTO
        /// </summary>
        Task<Result<ExaminationDetailDto>> GetExaminationDetailDtoAsync(int examinationId);

        #endregion

        #region Advanced Features

        /// <summary>
        /// In phiếu khám (trả về dữ liệu để UI render PDF/Print)
        /// </summary>
        Task<Result<ExaminationPrintDto>> GetExaminationForPrintAsync(int examinationId);

        /// <summary>
        /// Xuất báo cáo thống kê lượt khám theo ngày ra Excel (byte[])
        /// </summary>
        Task<Result<byte[]>> ExportDailyExaminationReportAsync(DateTime date);

        /// <summary>
        /// Xuất báo cáo thống kê doanh thu
        /// </summary>
        Task<Result<byte[]>> ExportRevenueReportAsync(DateTime fromDate, DateTime toDate, string groupBy = "day");

        #endregion
    }

    // DTO bổ sung cho chi tiết phiếu khám
    public class ExaminationDetailDto
    {
        public int ExaminationId { get; set; }
        public string ExaminationCode { get; set; } = string.Empty;
        public DateTime ExaminationDate { get; set; }
        public Patient Patient { get; set; } = null!;
        public Doctor Doctor { get; set; } = null!;
        public string Symptoms { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public decimal ExaminationFee { get; set; }
        public List<PrescriptionDetailDto> Prescriptions { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class PrescriptionDetailDto
    {
        public int PrescriptionId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string MedicineCode { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Dosage { get; set; } = string.Empty;
        public string UsageInstructions { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}