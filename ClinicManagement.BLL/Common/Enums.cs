namespace ClinicManagement.Business.Common
{
    public enum Gender
    {
        Nam = 1,
        Nữ = 2,
        Khác = 3
    }

    public enum BloodType
    {
        A = 1,
        B = 2,
        AB = 3,
        O = 4,
        Unknown = 0
    }

    public enum TransactionType
    {
        Import = 1,    // Nhập kho
        Export = 2,    // Xuất kho (bán thuốc)
        Adjustment = 3 // Điều chỉnh (hao hụt, hết hạn, kiểm kê)
    }

    public enum UserRole // Có thể thay bằng Role entity, nhưng enum này dùng cho phân quyền nhanh
    {
        Admin = 1,
        Doctor = 2,
        Nurse = 3,
        Receptionist = 4, // Lễ tân
        Pharmacist = 5    // Dược sĩ
    }

    public enum AuditAction
    {
        Login,
        Logout,
        Create,
        Update,
        Delete,
        View,
        Print,
        Export
    }

    public enum ReportType
    {
        DailyExamination = 1,
        Revenue = 2,
        MedicineUsage = 3,
        PatientStatistics = 4,
        LowStockAlert = 5,
        ExpiryAlert = 6
    }

    public enum Permission // Dùng cho phân quyền chi tiết (nếu cần RBAC nâng cao)
    {
        ManagePatients,
        ManageDoctors,
        CreateExamination,
        ManageMedicine,
        ViewReports,
        ManageUsers,
        ManageRoles
    }
}