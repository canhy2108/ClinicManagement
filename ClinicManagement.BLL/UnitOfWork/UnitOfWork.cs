using ClinicManagement.Data;
using ClinicManagement.Data.Interfaces;
using ClinicManagement.Data.Repositories;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace ClinicManagement.Business.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ClinicDbContext _context;
        private IDbContextTransaction? _transaction;

        // Repository chính
        public IPatientRepository Patients { get; private set; }
        public IDoctorRepository Doctors { get; private set; }
        public IExaminationRepository Examinations { get; private set; }
        public IMedicineRepository Medicines { get; private set; }
        public IUserRepository Users { get; private set; }

        // Repository phụ
        public IRepository<Role> Roles { get; private set; }
        public IRepository<Prescription> Prescriptions { get; private set; }
        public IRepository<MedicineTransaction> MedicineTransactions { get; private set; }
        public IRepository<AuditLog> AuditLogs { get; private set; }

        public UnitOfWork(ClinicDbContext context)
        {
            _context = context;

            // Khởi tạo các repository
            Patients = new PatientRepository(_context);
            Doctors = new DoctorRepository(_context);
            Examinations = new ExaminationRepository(_context);
            Medicines = new MedicineRepository(_context);
            Users = new UserRepository(_context);

            Roles = new Repository<Role>(_context);
            Prescriptions = new Repository<Prescription>(_context);
            MedicineTransactions = new Repository<MedicineTransaction>(_context);
            AuditLogs = new Repository<AuditLog>(_context);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                _transaction.Dispose();  
                _transaction = null;     
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                _transaction.Dispose();  
                _transaction = null;     
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();  
        }
    }
}