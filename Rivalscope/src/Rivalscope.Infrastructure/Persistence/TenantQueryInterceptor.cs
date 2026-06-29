using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Ports;
using Rivalscope.Domain.Entities;

namespace Rivalscope.Infrastructure.Persistence;

public class TenantQueryInterceptor : IQueryExpressionInterceptor
{
    private static readonly MethodInfo WhereMethod =
        typeof(Queryable).GetMethods()
            .First(m => m.Name == "Where"
                && m.GetParameters().Length == 2
                && m.IsGenericMethodDefinition);

    private static readonly MethodInfo PropertyMethod =
        typeof(EF).GetMethod(nameof(EF.Property), [typeof(object), typeof(string)])!;

    private readonly ITenantService _tenantService;
    private readonly ILogger<TenantQueryInterceptor> _logger;

    public TenantQueryInterceptor(ITenantService tenantService, ILogger<TenantQueryInterceptor> logger)
    {
        _tenantService = tenantService;
        _logger = logger;
    }

    public Expression QueryCompilationStarting(
        Expression query, QueryExpressionEventData data)
    {
        var tenantId = _tenantService.GetTenantId();
        if (tenantId == Guid.Empty)
        {
            _logger.LogTrace("No tenant filter applied (tenant ID is empty)");
            return query;
        }

        var elementType = GetElementType(query.Type);
        if (elementType is null || !typeof(ITenantScoped).IsAssignableFrom(elementType))
        {
            _logger.LogTrace("No tenant filter applied for non-scoped entity type {EntityType}", elementType?.Name);
            return query;
        }

        _logger.LogDebug("Applying tenant filter TeamId={TenantId} on {EntityType}", tenantId, elementType.Name);
        var parameter = Expression.Parameter(elementType, "e");
        var propertyAccess = Expression.Call(
            PropertyMethod, parameter, Expression.Constant("TeamId"));
        var tenantConst = Expression.Constant(tenantId);
        var body = Expression.Equal(propertyAccess, tenantConst);
        var lambda = Expression.Lambda(body, parameter);

        var whereGeneric = WhereMethod.MakeGenericMethod(elementType);
        return Expression.Call(whereGeneric, query, Expression.Quote(lambda));
    }

    private static Type? GetElementType(Type type)
    {
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IQueryable<>))
            return type.GetGenericArguments()[0];

        return type.GetInterfaces()
            .FirstOrDefault(i => i.IsGenericType
                && i.GetGenericTypeDefinition() == typeof(IQueryable<>))
            ?.GetGenericArguments()[0];
    }
}
