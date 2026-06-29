using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rivalscope.Application.Features.Briefings;
using Rivalscope.Application.Features.ChangeDetection;
using Rivalscope.Application.Ports;
using Rivalscope.Application.Services;
using Rivalscope.Infrastructure.Tenancy;
using Rivalscope.Infrastructure.Adapters;
using Rivalscope.Infrastructure.BackgroundJobs;
using Rivalscope.Infrastructure.Messaging;
using Rivalscope.Infrastructure.Persistence;

namespace Rivalscope.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ITenantService, Tenancy.TenantService>();
        services.AddScoped<TenantQueryInterceptor>();

        services.AddScoped<AuditInterceptor>();

        services.AddDbContext<RivalscopeDbContext>((sp, options) =>
        {
            var tenantInterceptor = sp.GetRequiredService<TenantQueryInterceptor>();
            var auditInterceptor = sp.GetRequiredService<AuditInterceptor>();
            options.UseNpgsql(config.GetConnectionString("Default"));
            options.AddInterceptors(tenantInterceptor, auditInterceptor);
        });

        services.AddMassTransit(bus =>
        {
            bus.AddConsumer<ChangeDetectedConsumer>();

            bus.UsingAzureServiceBus((ctx, cfg) =>
            {
                cfg.Host(config["Azure:ServiceBus:ConnectionString"]);
                cfg.ConfigureEndpoints(ctx);
            });
        });

        services.AddScoped<RoleService>();
        services.AddScoped<SourceMonitorService>();
        services.AddScoped<FeedbackRetrainingService>();
        services.AddScoped<ICompetitorRepository, CompetitorRepository>();
        services.AddScoped<IChangeEventRepository, ChangeEventRepository>();
        services.AddScoped<IBriefingRepository, BriefingRepository>();
        services.AddScoped<IBattlecardRepository, BattlecardRepository>();
        services.AddScoped<IAlertConfigRepository, AlertConfigRepository>();
        services.AddScoped<SlackAlertAdapter>();
        services.AddScoped<EmailAlertAdapter>();
        services.AddHttpClient<AiServiceClient>();

        services.AddScoped<INotificationHandler<ChangeScoredNotification>, ChangeScoredHandler>();
        services.AddScoped<INotificationHandler<BriefingGeneratedNotification>, BriefingGeneratedHandler>();

        services.AddHostedService<MonitoringWorker>();
        services.AddHostedService<OutboxDispatcher>();
        services.AddHostedService<WorkflowMonitor>();

        return services;
    }
}
