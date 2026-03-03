using System;

namespace GarageSaaS.Application.Common.Interfaces
{
    public interface ITenantProvider
    {
        string GetTenantSubdomain();
        Guid GetTenantGuid();
    }
}