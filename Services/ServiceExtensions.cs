using Microsoft.Extensions.DependencyInjection;

namespace ContractMonthlyClaimSystem.Services
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IClaimService, ClaimService>();
            services.AddScoped<IFileService, FileService>();
            return services;
        }
    }
}