using GarageSaaS.Infrastructure.MultiTenancy;
using Microsoft.AspNetCore.Http;

namespace GarageSaaS.API.Middleware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, TenantProvider tenantProvider)
        {
            var host = context.Request.Host.Host; // superauto.localhost
            var subdomain = host.Split('.')[0];

            // ⚠ For now use dummy GUID until we wire DB lookup
            var garageId = Guid.Parse("00000000-0000-0000-0000-000000000001");

            tenantProvider.SetTenant(subdomain, garageId);

            await _next(context);
        }
    }
}