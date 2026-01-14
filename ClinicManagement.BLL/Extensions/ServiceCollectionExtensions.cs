using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.Services;
using ClinicManagement.Data.Interfaces;
using ClinicManagement.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicManagement.Business.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            // Đăng ký các Repository (nếu chưa đăng ký ở Data layer)
            services.AddScoped<IUserRepository, UserRepository>();
            // thêm các repo khác nếu cần: IPatientRepository, ...

            // Đăng ký các Service (BLL)
            services.AddScoped<IUserService, UserService>();
            // thêm các service khác: services.AddScoped<IPatientService, PatientService>();

            return services;
        }
    }
}