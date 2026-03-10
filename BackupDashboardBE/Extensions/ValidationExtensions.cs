using BackupDashboardBE.BLL.Validators.UserValidator;
using FluentValidation.AspNetCore;
using FluentValidation;
using BackupDashboardBE.BLL.Validators.AuthValidator;
using BackupDashboardBE.BLL.Validators.Company;

namespace BackupDashboardBE.API.Extensions
{
    public static class ValidationExtensions
    {
        public static IServiceCollection AddCustomValidation(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<POSTUserDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<PUTUserDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
            services.AddValidatorsFromAssemblyContaining<POSTCompanyDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<PUTCompanyDtoValidator>();
            return services;
        }
    }
}
