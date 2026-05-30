using FNF.EscrowAutomation.CPL.Infrastructure.Messaging;
using FNF.EscrowAutomation.CPL.Infrastructure.Persistence;
using FNF.EscrowAutomation.CPL.Worker;
using FNF.EscrowAutomation.CPL.Worker.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddWorkerServices(builder.Configuration);

builder.Services.AddHostedService<Worker>();

builder.Services.AddSingleton<ServiceBusSubscriber>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration["AzureSettings:SqlConnectionString"],
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure();
        }));

var host = builder.Build();

host.Run();


