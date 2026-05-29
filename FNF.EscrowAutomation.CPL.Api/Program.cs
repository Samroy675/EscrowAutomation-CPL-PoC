using FNF.EscrowAutomation.CPL.Api.EndPoints;
using FNF.EscrowAutomation.CPL.Api.Extensions;
using FNF.EscrowAutomation.CPL.Infrastructure.Persistence;
using FNF.EscrowAutomation.CPL.Shared.Configurations;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<AzureSettings>(builder.Configuration.GetSection("AzureSettings"));

builder.Services.AddApplicationServices(builder.Configuration);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SqlConnectionString"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure();
        }));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapOrderEndPoints();
app.Run();
