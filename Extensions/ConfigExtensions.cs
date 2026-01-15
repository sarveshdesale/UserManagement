using Backend.DB;
using Backend.Services;

namespace Backend.Extensions
{
    public static partial class ServicesAndRepoExtensions
    {
        public static void RegisterServicesAndRepo(this WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<LoggingService>();
            RegisterEnergyMeterDependencies(builder.Services);
            RegisterUserMasterDependencies(builder.Services);
            RegisterDepartmentDependencies(builder.Services);
        }

        private static void RegisterEnergyMeterDependencies(IServiceCollection Services)
        {
            Services.AddSingleton<EnergyMeterService>();
            Services.AddSingleton<EnergyMeterRepository>();
        }

        private static void RegisterUserMasterDependencies(IServiceCollection Services)
        {
            Services.AddSingleton<UserMasterService>();
            Services.AddSingleton<UserMasterRepository>();
        }

        private static void RegisterDepartmentDependencies(IServiceCollection Services)
        {
            Services.AddSingleton<DepartmentService>();
            Services.AddSingleton<DepartmentRepository>();
        }
    }
}
