using GarageSaaS.Application.Common.Interfaces;

namespace GarageSaaS.Infrastructure.MultiTenancy
{
    public class TenantProvider : ITenantProvider
    {
        private string? _tenantSubdomain;
        private Guid? _tenantGuid;

        public void SetTenant(string subdomain, Guid garageId)
        {
            _tenantSubdomain = subdomain;
            _tenantGuid = garageId;
        }

        public string GetTenantSubdomain()
            => _tenantSubdomain ?? throw new Exception("Tenant subdomain not set.");

        public Guid GetTenantGuid()
            => _tenantGuid ?? throw new Exception("Tenant garageId not set.");
    }
}