using BackupDashboardBE.API.Providers;
using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.BLL.LogParsing;
using BackupDashboardBE.BLL.Services;

namespace BackupDashboardBE.API.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // 1. Core / HTTP
            services.AddScoped<ITenantProvider, TenantProvider>();

            //// 2. Utils
            services.AddSingleton<ILogParser, ResticLogParser>();
            services.AddScoped<IJwtService, JwtService>();

            //// 3. Business Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICompany, CompanyService>();
            services.AddScoped<IUser, UserService>();
            services.AddScoped<IBackupLog, BackupLogService>();
            services.AddScoped<IResourceService, ResourceService>();
            services.AddScoped<IDashboardService, DashboardService>();
            //services.AddScoped<IBackupResourceService, BackupResourceService>();
            //services.AddScoped<IBackupLogService, BackupLogService>();
            //services.AddScoped<IDashboardService, DashboardService>();

            return services;
        }
    }
}
