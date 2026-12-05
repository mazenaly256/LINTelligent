using Hangfire;
using Hangfire.InMemory;
using LINTelligent.Application.Contracts.Interfaces;
using LINTelligent.Application.Services.Implementations;
using LINTelligent.Application.Services.Interfaces;
using LINTelligent.Infrastructure.Clients.Gemini;
using LINTelligent.Infrastructure.Clients.GitHub;
using LINTelligent.Infrastructure.Persistence;
using LINTelligent.Infrastructure.Persistence.Repositories;
using LINTelligent.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

string dbConnectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new KeyNotFoundException("Database connection string is not found.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(dbConnectionString));

builder.Services.AddHttpClient();

builder.Services.AddHttpClient("GitHubClient")
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        AllowAutoRedirect = false
    });

builder.Services.AddScoped<ILLMClient, GeminiClient>();
builder.Services.AddScoped<IGitHubClient, GitHubClient>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

builder.Services.AddOpenApi();

builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseInMemoryStorage(new InMemoryStorageOptions  // in RAM for instant execution and zero DB polling
    {
        MaxExpirationTime = TimeSpan.FromMinutes(1)
    }));

builder.Services.AddHangfireServer();       // starts the background workers

var app = builder.Build();

app.MapOpenApi();

app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "LINTelligent"));

app.MapControllers();

app.UseHangfireDashboard("/hangfire");

app.Run();
