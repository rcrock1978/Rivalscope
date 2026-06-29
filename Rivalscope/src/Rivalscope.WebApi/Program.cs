using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Rivalscope.Application;
using Rivalscope.Infrastructure;
using Rivalscope.Infrastructure.Middleware;
using Rivalscope.Infrastructure.Persistence;
using Rivalscope.WebApi.Endpoints;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Context;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Compact;


var logPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "logs");
Directory.CreateDirectory(logPath);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Verbose()
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithProperty("Application", "Rivalscope")
    .WriteTo.Console(restrictedToMinimumLevel: LogEventLevel.Information)

    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(HasProperty("OperationType"))
        .WriteTo.File(
            formatter: new CompactJsonFormatter(),
            path: Path.Combine(logPath, "rivalscope-all-.log"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 90,
            restrictedToMinimumLevel: LogEventLevel.Verbose))

    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(WithOpType("Create"))
        .WriteTo.File(
            formatter: new CompactJsonFormatter(),
            path: Path.Combine(logPath, "create-.log"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 90,
            restrictedToMinimumLevel: LogEventLevel.Verbose))

    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(WithOpType("Read"))
        .WriteTo.File(
            formatter: new CompactJsonFormatter(),
            path: Path.Combine(logPath, "read-.log"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 90,
            restrictedToMinimumLevel: LogEventLevel.Verbose))

    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(WithOpType("Update"))
        .WriteTo.File(
            formatter: new CompactJsonFormatter(),
            path: Path.Combine(logPath, "update-.log"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 90,
            restrictedToMinimumLevel: LogEventLevel.Verbose))

    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(WithOpType("Delete"))
        .WriteTo.File(
            formatter: new CompactJsonFormatter(),
            path: Path.Combine(logPath, "delete-.log"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 90,
            restrictedToMinimumLevel: LogEventLevel.Verbose))

    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(HasProperty("AuditEntry"))
        .WriteTo.File(
            formatter: new CompactJsonFormatter(),
            path: Path.Combine(logPath, "audit-.log"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 365,
            restrictedToMinimumLevel: LogEventLevel.Information))

    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, cfg) =>
    {
        cfg.ReadFrom.Configuration(ctx.Configuration);
        cfg.Enrich.FromLogContext();
        cfg.Enrich.WithMachineName();
        cfg.Enrich.WithProperty("Application", "Rivalscope");
        cfg.MinimumLevel.Verbose();
    });

    Log.ForContext<Program>().Information("Application starting up");

    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
    });

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.Authority = builder.Configuration["Auth:Authority"];
            options.Audience = builder.Configuration["Auth:Audience"];
            options.RequireHttpsMetadata = false;
        });
    builder.Services.AddAuthorization();

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    builder.Services.AddOpenApi();

    builder.Services.AddRateLimiter(_ => _
        .AddFixedWindowLimiter("default", opts =>
        {
            opts.PermitLimit = 100;
            opts.Window = TimeSpan.FromMinutes(1);
            opts.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            opts.QueueLimit = 10;
        })
        .AddFixedWindowLimiter("auth", opts =>
        {
            opts.PermitLimit = 10;
            opts.Window = TimeSpan.FromMinutes(1);
        }));

    builder.Services.AddHealthChecks()
        .AddDbContextCheck<RivalscopeDbContext>(name: "postgres");

    var app = builder.Build();

    app.UseForwardedHeaders(new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
    });

    app.UseSecurityHeaders(security => security
        .AddDefaultSecurityHeaders()
        .AddFrameOptionsDeny()
        .AddContentTypeOptionsNoSniff()
        .AddXssProtectionDisabled()
        .AddStrictTransportSecurityMaxAge(300)
    );

    app.UseCors();
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();

    app.UseMiddleware<AiGuardrailMiddleware>();

    app.MapOpenApi();
    app.MapScalarApiReference();

    CompetitorEndpoints.Map(app);
    ChangeEndpoints.Map(app);
    BriefingEndpoints.Map(app);
    BattlecardEndpoints.Map(app);
    AlertEndpoints.Map(app);

    app.MapGet("/health", async (HealthCheckService healthChecks, ILogger<Program> logger) =>
    {
        var report = await healthChecks.CheckHealthAsync();
        var status = report.Status == Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy
            ? "healthy" : "degraded";
        var checks = report.Entries.ToDictionary(
            e => e.Key, e => e.Value.Status.ToString());
        logger.LogInformation("Health check result: {Status}, checks: {@Checks}", status, checks);
        return report.Status == Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy
            ? Results.Ok(new { status, checks })
            : Results.Json(new { status, checks }, statusCode: 503);
    });

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program
{
    private static Func<LogEvent, bool> WithOpType(string op) =>
        le => le.Properties.TryGetValue("OperationType", out var p)
              && p.ToString().Trim('"') == op;

    private static Func<LogEvent, bool> HasProperty(string name) =>
        le => le.Properties.ContainsKey(name);
}
