using System.Security.Claims;
using Clinica.Infrastructure.Tenancy;

namespace Clinica.Api.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenant)
    {
        var user = context.User;
        var role = user.FindFirst("role")?.Value;
        var clinicIdStr = user.FindFirst("clinicId")?.Value;

        var isSuper = role == "super_admin";
        tenant.MarkSuperAdmin(isSuper);

        if (!string.IsNullOrEmpty(clinicIdStr) && Guid.TryParse(clinicIdStr, out var clinicId) && clinicId != Guid.Empty)
        {
            tenant.SetTenant(clinicId);
        }

        if (isSuper)
        {
            var headerClinic = context.Request.Headers["X-Clinic-Id"].FirstOrDefault();
            if (Guid.TryParse(headerClinic, out var overrideId) && overrideId != Guid.Empty)
            {
                tenant.SetTenant(overrideId);
            }
        }

        await _next(context);
    }
}
