namespace ClinicManagement.Business.Common
{
    public static class Constants
    {
        // Mã tự động sinh
        public const string PatientCodePrefix = "BN";
        public const string ExaminationCodePrefix = "PK";
        public const string MedicineCodePrefix = "TH";
        public const string DoctorCodePrefix = "BS";

        public const int CodeLength = 5; // 00001

        // Giới hạn dữ liệu
        public const int MaxExaminationPerDayPerPatient = 1;
        public const int NearExpiryWarningDays = 30;
        public const int DefaultPageSize = 20;
        public const int MaxPageSize = 100;

        // Phí mặc định
        public const decimal DefaultExaminationFee = 100000; // 100.000 VNĐ

        // Thông báo
        public static class Messages
        {
            public const string LoginSuccess = "Đăng nhập thành công!";
            public const string LoginFailed = "Tên đăng nhập hoặc mật khẩu không đúng.";
            public const string AccountLocked = "Tài khoản của bạn đã bị khóa.";
            public const string Unauthorized = "Bạn không có quyền truy cập chức năng này.";
            public const string DataNotFound = "Không tìm thấy dữ liệu.";
            public const string SaveSuccess = "Lưu thành công!";
            public const string DeleteSuccess = "Xóa thành công!";
            public const string OperationFailed = "Thao tác thất bại. Vui lòng thử lại.";
            public const string UpdateSuccess = "Cập nhật thành công!";
        }

        // Cấu hình file export
        public static class Export
        {
            public const string ExcelFileExtension = ".xlsx";
            public const string PdfFileExtension = ".pdf";
            public const string DefaultFileNameDateFormat = "yyyyMMdd_HHmm";
            public const string ReportFolder = "Reports";
        }

        // Cấu hình bảo mật
        public static class Security
        {
            public const int PasswordMinLength = 6;
            public const int MaxLoginAttempts = 5;
            public const int LockoutMinutes = 30;
        }
    }
}