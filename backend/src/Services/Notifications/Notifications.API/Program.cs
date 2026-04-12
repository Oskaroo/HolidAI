using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using HolidAI.BuildingBlocks.Common;
using HolidAI.Services.Notifications.Application;
using HolidAI.Services.Notifications.Infrastructure;
using HolidAI.Services.Notifications.Infrastructure.Persistance;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsProduction())
    builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

var config = builder.Configuration;

builder.Services.AddControllers(c => c.Filters.Add<ApiExceptionFilterAttribute>())
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(config);

builder.Services.AddHealthChecks()
    .AddNpgSql(
        config.GetConnectionString("DefaultConnection")!,
        name: "database",
        tags: ["ready"]);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "holidai.com",
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(config["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret is not configured.")))
        };
    });

builder.Services.AddAuthorization();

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

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");
app.MapHealthChecks(
    "/health/ready",
    new HealthCheckOptions { Predicate = r => r.Tags.Contains("ready") });

app.Run();
