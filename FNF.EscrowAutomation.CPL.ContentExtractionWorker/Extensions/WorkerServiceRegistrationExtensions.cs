using FNF.EscrowAutomation.CPL.Infrastructure.DependencyInjection;
using FNF.EscrowAutomation.CPL.Shared.Configurations;

namespace FNF.EscrowAutomation.CPL.Worker.Extensions
{
    public static class WorkerServiceRegistrationExtensions
    {
        public static IServiceCollection AddWorkerServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AzureSettings>(configuration.GetSection("AzureSettings"));

            services.AddInfrastructureServices(configuration);

            return services;
        }
    }
}
