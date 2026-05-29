using FNF.EscrowAutomation.CPL.Infrastructure.Persistence;
using FNF.EscrowAutomation.CPL.ValidationWorker;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);


builder.Services.AddHostedService<Worker>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SqlConnectionString"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure();
        }));

var host = builder.Build();
host.Run();
