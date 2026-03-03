using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Infrastructure.Repositories
{
    public class GarageRepository : IGarageRepository
    {
        private readonly GarageDbContext _context;

        public GarageRepository(GarageDbContext context)
        {
            _context = context;
        }

        public async Task<bool> SubdomainExistsAsync(string subdomain, CancellationToken cancellationToken)
        {
            return await _context.Garages
                .AnyAsync(g => g.Subdomain == subdomain, cancellationToken);
        }

        public async Task AddAsync(Garage garage, CancellationToken cancellationToken)
        {
            _context.Garages.Add(garage);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}