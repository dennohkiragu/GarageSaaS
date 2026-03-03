using GarageSaaS.Domain.Entities;

namespace GarageSaaS.Application.Common.Interfaces
{
    public interface IGarageRepository
    {
        Task<bool> SubdomainExistsAsync(string subdomain, CancellationToken cancellationToken);
        Task AddAsync(Garage garage, CancellationToken cancellationToken);
    }
}