using GarageSaaS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Garage> Garages { get; }
        DbSet<Customer> Customers { get; }
        DbSet<Car> Cars { get; }
        DbSet<Mechanic> Mechanics { get; }
        DbSet<JobCard> JobCards { get; }
        DbSet<Invoice> Invoices { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}