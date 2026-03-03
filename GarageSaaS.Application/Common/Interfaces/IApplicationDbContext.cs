using GarageSaaS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace GarageSaaS.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Garage> Garages { get; }
        DbSet<Car> Cars { get; }
        DbSet<Mechanic> Mechanics { get; }
        DbSet<JobCard> JobCards { get; }
        DbSet<Invoice> Invoices { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}