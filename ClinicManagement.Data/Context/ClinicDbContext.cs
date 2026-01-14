using System.Collections.Generic;
using System.Reflection.Emit;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Data
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options)
        {
        }

        // DbSets cho các Entity
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<Doctor> Doctors { get; set; } = null!;
        public DbSet<Patient> Patients { get; set; } = null!;
        public DbSet<Examination> Examinations { get; set; } = null!;
        public DbSet<Prescription> Prescriptions { get; set; } = null!;
        public DbSet<Medicine> Medicines { get; set; } = null!;
        public DbSet<MedicineTransaction> MedicineTransactions { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==================== Cấu hình các Entity ====================

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Username).IsUnique();

                entity.HasOne(e => e.Role)
                      .WithMany(r => r.Users)
                      .HasForeignKey(e => e.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Role
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.RoleId);
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.RoleName).IsUnique();
            });

            // Doctor
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(e => e.DoctorId);
                entity.Property(e => e.Specialty).IsRequired().HasMaxLength(100);
                

                entity.HasOne<User>()
                      .WithOne()
                      .HasForeignKey<Doctor>(d => d.DoctorId); // Nếu Doctor có thể có UserAccount (1-1)
            });

            // Patient
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(e => e.PatientId);
                entity.Property(e => e.PatientCode).IsRequired().HasMaxLength(20);
                entity.HasIndex(e => e.PatientCode).IsUnique();
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
            });

            // Examination
            modelBuilder.Entity<Examination>(entity =>
            {
                entity.HasKey(e => e.ExaminationId);
                entity.Property(e => e.ExaminationCode).IsRequired().HasMaxLength(20);
                entity.HasIndex(e => e.ExaminationCode).IsUnique();

                entity.HasOne(e => e.Patient)
                      .WithMany(p => p.Examinations)
                      .HasForeignKey(e => e.PatientId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Doctor)
                      .WithMany(d => d.Examinations)
                      .HasForeignKey(e => e.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.CreatedBy)
                      .WithMany()
                      .HasForeignKey(e => e.CreatedByUserId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.Ignore(e => e.Rating);
                entity.Ignore(e => e.ExaminationTime);
            });

            // Prescription
            modelBuilder.Entity<Prescription>(entity =>
            {
                entity.HasKey(e => e.PrescriptionId);

                entity.HasOne(e => e.Examination)
                      .WithMany(ex => ex.Prescriptions)
                      .HasForeignKey(e => e.ExaminationId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Medicine)
                      .WithMany(m => m.Prescriptions)
                      .HasForeignKey(e => e.MedicineId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Medicine
            modelBuilder.Entity<Medicine>(entity =>
            {
                entity.HasKey(e => e.MedicineId);
                entity.Property(e => e.MedicineCode).IsRequired().HasMaxLength(20);
                entity.HasIndex(e => e.MedicineCode).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            });

            // MedicineTransaction
            modelBuilder.Entity<MedicineTransaction>(entity =>
            {
                entity.HasKey(e => e.TransactionId);

                entity.HasOne(e => e.Medicine)
                      .WithMany(m => m.Transactions)
                      .HasForeignKey(e => e.MedicineId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.RelatedExamination)
                      .WithMany()
                      .HasForeignKey(e => e.RelatedExaminationId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.PerformedBy)
                      .WithMany()
                      .HasForeignKey(e => e.PerformedByUserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // AuditLog
            // Trong OnModelCreating
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.LogId);
                entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
                entity.Property(e => e.EntityName).IsRequired().HasMaxLength(50);

                entity.Property(e => e.IpAddress).HasMaxLength(45);     
                entity.Property(e => e.UserAgent).HasMaxLength(500);    

                entity.HasOne(e => e.User)
                      .WithMany(u => u.AuditLogs)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}