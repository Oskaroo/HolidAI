using System.Reflection;
using HolidAI.BuildingBlocks.Common;
using HolidAI.Services.Identity.Application;
using HolidAI.Services.Identity.Application.Commons.Models;
using HolidAI.Services.Identity.Infrastructure;
using HolidAI.Services.Identity.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsProduction())
    builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

builder.Services.AddControllers(c => c.Filters.Add<ApiExceptionFilterAttribute>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHealthChecks()
    .AddNpgSql(
        builder.Configuration.GetConnectionString("DefaultConnection")!,
        name: "database",
        tags: ["ready"]);

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("HolidAI.Identity"))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation()
            .AddSource("HolidAI.Identity")
            .AddConsoleExporter();
    })
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddRuntimeInstrumentation()
            .AddConsoleExporter();
    });

builder.Services.Configure<AuthConfiguration>(builder.Configuration.GetSection("Jwt"));

var authConfig = builder.Configuration.GetSection("Jwt").Get<AuthConfiguration>();
if (string.IsNullOrEmpty(authConfig?.Secret))
    throw new InvalidOperationException(
        "Jwt:Secret is not configured. Please set it in the user secrets.");

var app = builder.Build();

if (builder.Configuration.GetValue("ALLOW_MIGRATION", true))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
