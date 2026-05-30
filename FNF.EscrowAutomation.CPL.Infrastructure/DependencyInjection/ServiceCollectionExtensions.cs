using FNF.EscrowAutomation.CPL.Application.Interfaces;
using FNF.EscrowAutomation.CPL.Application.Services;
using FNF.EscrowAutomation.CPL.Domain.Interfaces;
using FNF.EscrowAutomation.CPL.Infrastructure.AI;
using FNF.EscrowAutomation.CPL.Infrastructure.External;
using FNF.EscrowAutomation.CPL.Infrastructure.Messaging;
using FNF.EscrowAutomation.CPL.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FNF.EscrowAutomation.CPL.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IServiceBusPublisher, ServiceBusPublisher>();

            services.AddSingleton<ServiceBusSubscriber>();

            services.AddSingleton<IDocumentIntelligenceService, DocumentIntelligenceService>();

            services.AddSingleton<IAzureOpenAiService, AzureOpenAiService>();

            services.AddScoped<IExtractedDocumentRepository, ExtractedDocumentRepository>();

            services.AddScoped<IMockSpsService, MockSpsService>();

            services.AddScoped<IValidationService, ValidationService>();

            services.AddScoped<IValidationResultRepository, ValidationResultRepository>();

            services.AddScoped<IOrderRepository, OrderRepository>();

            services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration["AzureSettings:SqlConnectionString"]));


            return services;
        }
    }
}
