using GarageSaaS.Infrastructure;
using GarageSaaS.Infrastructure.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.API.Middleware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, GarageDbContext db, TenantProvider tenantProvider)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";

            // ✅ allow swagger + bootstrapping garage creation (no tenant yet)
            if (path.StartsWith("/swagger") ||
                (path.StartsWith("/api/garages") && context.Request.Method == "POST"))
            {
                await _next(context);
                return;
            }

            var host = context.Request.Host.Host; // e.g. superauto.localhost OR superauto.yourapp.com
            var subdomain = GetSubdomain(host);

            // Allow non-tenant calls in dev (localhost, 127.0.0.1)
            if (string.IsNullOrWhiteSpace(subdomain))
            {
                await _next(context);
                return;
            }

            var garage = await db.Garages
                .AsNoTracking()
                .SingleOrDefaultAsync(g => g.Subdomain == subdomain);

            if (garage is null)
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsync($"Tenant '{subdomain}' not found.");
                return;
            }

            if (!garage.IsActive)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync($"Tenant '{subdomain}' is inactive.");
                return;
            }

            tenantProvider.SetTenant(subdomain, garage.Id);
            await _next(context);
        }

        private static string? GetSubdomain(string host)
        {
            host = host.Split(':')[0]; // remove port if present

            if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase)) return null;
            if (host.Equals("127.0.0.1")) return null;

            var parts = host.Split('.');
            if (parts.Length < 2) return null;

            return parts[0].ToLowerInvariant();
        }
    }
}