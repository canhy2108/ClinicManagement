// ClinicManagement.Business/UnitOfWork/IUnitOfWork.cs
using ClinicManagement.Data.Interfaces;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        // Các repository chính (có interface riêng vì nghiệp vụ phức tạp)
        IPatientRepository Patients { get; }
        IDoctorRepository Doctors { get; }
        IExaminationRepository Examinations { get; }
        IMedicineRepository Medicines { get; }
        IUserRepository Users { get; }

        // Các repository phụ (dùng base Repository<T> là đủ)
        IRepository<Role> Roles { get; }
        IRepository<Prescription> Prescriptions { get; }
        IRepository<MedicineTransaction> MedicineTransactions { get; }
        IRepository<AuditLog> AuditLogs { get; }

        // Quản lý transaction
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task SaveAsync();

        // Save changes (gọi SaveChanges trên DbContext)
        Task<int> SaveChangesAsync();
    }
}