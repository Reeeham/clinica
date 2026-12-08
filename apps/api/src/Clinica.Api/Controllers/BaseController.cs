using System.Security.Claims;
using Clinica.Domain.Enums;
using Clinica.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinica.Api.Controllers;

/// <summary>
/// Base controller that resolves the effective clinic ID.
/// For super admins, allows overriding via X-Clinic-Id header to manage any clinic.
/// </summary>
[ApiController]
[Authorize]
public abstract class BaseController : ControllerBase
{
    private readonly ITenantContext _tenant;

    protected BaseController(ITenantContext tenant)
    {
        _tenant = tenant;
    }

    protected Guid ClinicId => _tenant.TenantId;

    protected bool IsSuperAdmin => _tenant.IsSuperAdmin;

    protected string CurrentRole => User.FindFirst("role")?.Value ?? "";
}
