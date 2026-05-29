using FNF.EscrowAutomation.CPL.Shared.Configurations;
using FNF.EscrowAutomation.CPL.Infrastructure.DependencyInjection;

namespace FNF.EscrowAutomation.CPL.Api.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AzureSettings>(configuration.GetSection("AzureSettings"));

            services.AddInfrastructureServices(configuration);

            return services;
        }
    }
}
