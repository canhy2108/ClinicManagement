using ClinicManagement.Entities;
using System.Linq.Expressions;

namespace ClinicManagement.Data.Interfaces
{
    public interface IExaminationRepository : IRepository<Examination>
    {
        // === Các method đặc thù cho Examination ===

        /// <summary>
        /// Lấy phiếu khám theo mã phiếu (ExaminationCode)
        /// </summary>
        Task<Examination?> GetByExaminationCodeAsync(string examinationCode);

        /// <summary>
        /// Sinh mã phiếu khám mới tự động (PK00001, PK00002...)
        /// </summary>
        Task<string> GenerateNewExaminationCodeAsync();

        /// <summary>
        /// Lấy phiếu khám kèm đầy đủ thông tin: Bệnh nhân, Bác sĩ, Danh sách đơn thuốc + Thuốc
        /// </summary>
        Task<Examination?> GetExaminationFullDetailsAsync(int examinationId);

        /// <summary>
        /// Lấy danh sách phiếu khám theo bệnh nhân
        /// </summary>
        Task<IEnumerable<Examination>> GetByPatientIdAsync(int patientId, bool includeDetails = true);

        /// <summary>
        /// Lấy danh sách phiếu khám theo bác sĩ
        /// </summary>
        Task<IEnumerable<Examination>> GetByDoctorIdAsync(int doctorId, bool includeDetails = true);

        /// <summary>
        /// Lấy danh sách phiếu khám trong khoảng ngày
        /// </summary>
        Task<IEnumerable<Examination>> GetByDateRangeAsync(
            DateTime fromDate,
            DateTime toDate,
            bool includeDetails = false);

        /// <summary>
        /// Thống kê lượt khám theo ngày (chức năng bắt buộc)
        /// </summary>
        Task<int> GetExaminationCountByDateAsync(DateTime date);

        /// <summary>
        /// Thống kê lượt khám theo khoảng thời gian (ngày/tháng/năm)
        /// </summary>
        Task<Dictionary<DateTime, int>> GetExaminationCountByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "day"); // "day", "month", "year"

        /// <summary>
        /// Tìm kiếm phiếu khám nâng cao
        /// </summary>
        Task<IEnumerable<Examination>> AdvancedSearchAsync(
            string? patientKeyword = null,
            string? doctorKeyword = null,
            string? symptoms = null,
            string? diagnosis = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            decimal? minFee = null,
            decimal? maxFee = null);

        /// <summary>
        /// Lấy danh sách phiếu khám phân trang + tổng số
        /// </summary>
        Task<(IEnumerable<Examination> Examinations, int TotalCount)> GetExaminationsPagedAsync(
            int pageIndex = 1,
            int pageSize = 20,
            string? patientKeyword = null,
            string? doctorKeyword = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            Expression<Func<Examination, object>>? orderBy = null,
            bool ascending = true,
            bool includeDetails = false);

        /// <summary>
        /// Lấy top bệnh nhân khám nhiều nhất trong khoảng thời gian
        /// </summary>
        Task<IEnumerable<(Patient Patient, int ExaminationCount)>> GetTopPatientsAsync(
            DateTime fromDate,
            DateTime toDate,
            int topCount = 10);

        /// <summary>
        /// Lấy top chẩn đoán phổ biến nhất
        /// </summary>
        Task<IEnumerable<(string Diagnosis, int Count)>> GetTopDiagnosesAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int topCount = 10);

        /// <summary>
        /// Lấy top triệu chứng phổ biến nhất
        /// </summary>
        Task<IEnumerable<(string Symptom, int Count)>> GetTopSymptomsAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int topCount = 10);

        /// <summary>
        /// Thống kê doanh thu khám bệnh theo ngày/tháng
        /// </summary>
        Task<Dictionary<DateTime, decimal>> GetRevenueByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "day");

        /// <summary>
        /// Kiểm tra bệnh nhân đã khám trong ngày chưa (tránh lập phiếu trùng)
        /// </summary>
        Task<bool> HasPatientExaminedTodayAsync(int patientId, DateTime date);

        /// <summary>
        /// Lấy phiếu khám gần nhất của bệnh nhân
        /// </summary>
        Task<Examination?> GetLatestExaminationByPatientAsync(int patientId);

        /// <summary>
        /// Tìm kiếm nâng cao với phân trang và DTO
        /// </summary>
        //Task<(IEnumerable<ExaminationListDto> Examinations, int TotalCount)> GetExaminationsPagedWithDtoAsync(
        //    int pageIndex = 1,
        //    int pageSize = 20,
        //    string? patientKeyword = null,
        //    string? doctorKeyword = null,
        //    string? symptoms = null,
        //    string? diagnosis = null,
        //    DateTime? fromDate = null,
        //    DateTime? toDate = null,
        //    decimal? minFee = null,
        //    decimal? maxFee = null,
        //    Expression<Func<Examination, object>>? orderBy = null,
        //    bool ascending = true);
    }
}