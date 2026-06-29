using Microsoft.AspNetCore.Http;
using Rivalscope.Application.Ports;

namespace Rivalscope.Infrastructure.Tenancy;

public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid GetTenantId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
            return Guid.Empty;

        var teamIdClaim = httpContext.User.FindFirst("team_id")?.Value;
        return Guid.TryParse(teamIdClaim, out var id) ? id : Guid.Empty;
    }
}
