using System;
using System.Windows.Forms;
using ClinicManagement.Business.Extensions;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.Services;
using ClinicManagement.Business.UnitOfWork;
using ClinicManagement.Data;
using ClinicManagement.Data.Interfaces;
using ClinicManagement.Data.Repositories;
using ClinicManagement.UI;
using ClinicManagement.UI.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OfficeOpenXml;

namespace ClinicManagement.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ExcelPackage.License.SetNonCommercialPersonal("HaiMinh");

            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    var config = new ConfigurationBuilder()
                        .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .Build();

                    var connString = config.GetConnectionString("ClinicDbConnection");
                    if (string.IsNullOrEmpty(connString))
                        throw new InvalidOperationException("Không tìm thấy connection string 'ClinicDbConnection'");

                    services.AddDbContextFactory<ClinicDbContext>(opt =>
                        opt.UseSqlServer(connString), ServiceLifetime.Transient);

                    services.AddTransient<IUnitOfWork, UnitOfWork>();
                    services.AddTransient<IPatientRepository, PatientRepository>();
                    services.AddTransient<IDoctorRepository, DoctorRepository>();
                    services.AddTransient<IExaminationRepository, ExaminationRepository>();
                    services.AddTransient<IMedicineRepository, MedicineRepository>();

                    services.AddTransient<IAuthenticationService, AuthenticationService>();
                    services.AddTransient<IPatientService, PatientService>();
                    services.AddTransient<IDoctorService, DoctorService>();
                    services.AddTransient<IExaminationService, ExaminationService>();
                    services.AddTransient<IMedicineService, MedicineService>();
                    services.AddTransient<IAuditService, AuditService>();
                    services.AddTransient<IRoleService, RoleService>();

                    services.AddTransient<frmLogin>();
                    services.AddTransient<frmMain>();
                    services.AddTransient<frmPatient>();
                    services.AddTransient<frmDoctor>();
                    services.AddTransient<frmMedicine>();
                    services.AddTransient<frmExamination>();
                })
                .Build();

            var servicesProvider = host.Services;

            var loginForm = servicesProvider.GetRequiredService<frmLogin>();
            if (loginForm.ShowDialog() != DialogResult.OK || loginForm.CurrentUser == null)
                return;

            var mainForm = servicesProvider.GetRequiredService<frmMain>();
            mainForm.SetCurrentUser(loginForm.CurrentUser);

            Application.Run(mainForm);

            host.Dispose();
        }
    }
}