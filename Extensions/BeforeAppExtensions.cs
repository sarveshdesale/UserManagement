using Api.Authentication.Extensions;
using Backend.Data;
using Backend.Security;
using Kneo.Database.Adapter;
using Kneo.Db.Config.Model;

namespace Backend.Extensions
{
    public static partial class AppExtensions
    {
        public static void RegisterBeforeAppDependencies(this WebApplicationBuilder builder)
        {
            RegisterDbDependencies(builder);

            /* Remove this line */
            builder.RegisterAuthDependencies();

            /* Temp Lines */
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: "AllowAll",
                                  builder =>
                                  {
                                      builder.AllowAnyOrigin()
                                               .AllowAnyMethod()
                                               .AllowAnyHeader();
                                  });
            });

            builder.RegisterAppDependencies();
            builder.RegisterServicesAndRepo();
        }

        private static void RegisterDbDependencies(this WebApplicationBuilder builder)
        {
            IServiceCollection services = builder.Services;
            DbConfig dbConfig = builder.Configuration.GetSection("DbConfig").Get<DbConfig>() ?? throw new Exception("Missing DbConfig section in appsettings file !!");

            if (String.IsNullOrEmpty(dbConfig.DbUrl))
                throw new Exception("Missing DbConfig section in appsettings file !!");

            string decryptedDBUrl = DatabaseConnectionStringHandler.DecryptConnectionStringUrl(dbConfig.DbUrl);
            dbConfig.DbUrl = decryptedDBUrl;
            services.AddSingleton(dbConfig);
            services.AddSingleton<DBAdapter>();
        }
        private static void RegisterAppDependencies(this WebApplicationBuilder builder)
        {

            // Load configuration from appsettings.json
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            // Add services to the container.
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
            });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();  // Swagger for API documentation

            // Register the background validation service
            builder.Services.AddHostedService<ValidationBackgroundService>();
            // Register services and repositories
            //builder.Services.AddScoped<DatabaseConnection>();      // ADO.NET DB connection service


        }

    }
}
