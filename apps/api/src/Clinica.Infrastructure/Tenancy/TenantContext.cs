namespace Clinica.Infrastructure.Tenancy;

public interface ITenantContext
{
    Guid TenantId { get; }
    bool HasTenantScope { get; }
    bool IsSuperAdmin { get; }

    void SetTenant(Guid tenantId);
    void MarkSuperAdmin(bool isSuperAdmin);
    IDisposable BeginScope(Guid tenantId);
}

public class TenantContext : ITenantContext
{
    private readonly Stack<Guid> _stack = new();
    private Guid _tenantId = Guid.Empty;
    public Guid TenantId => _tenantId;
    public bool HasTenantScope => true;
    public bool IsSuperAdmin { get; private set; }

    public void MarkSuperAdmin(bool isSuperAdmin) => IsSuperAdmin = isSuperAdmin;

    public void SetTenant(Guid tenantId)
    {
        _tenantId = tenantId;
    }

    public IDisposable BeginScope(Guid tenantId)
    {
        _stack.Push(_tenantId);
        _tenantId = tenantId;
        return new PopOnDispose(this);
    }

    private sealed class PopOnDispose : IDisposable
    {
        private readonly TenantContext _ctx;
        public PopOnDispose(TenantContext ctx) => _ctx = ctx;
        public void Dispose()
        {
            if (_ctx._stack.Count > 0)
            {
                _ctx._tenantId = _ctx._stack.Pop();
            }
            else
            {
                _ctx._tenantId = Guid.Empty;
            }
        }
    }
}
