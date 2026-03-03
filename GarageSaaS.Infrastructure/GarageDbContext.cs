using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using GarageSaaS.Infrastructure.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Infrastructure
{
    public class GarageDbContext : DbContext, IApplicationDbContext
    {
        private readonly ITenantProvider _tenantProvider;

        public GarageDbContext(
            DbContextOptions<GarageDbContext> options,
            ITenantProvider tenantProvider)
            : base(options)
        {
            _tenantProvider = tenantProvider;
        }

        public DbSet<Garage> Garages => Set<Garage>();
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<Mechanic> Mechanics => Set<Mechanic>();
        public DbSet<JobCard> JobCards => Set<JobCard>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply multi-tenant query filters
            modelBuilder.Entity<Car>()
                .HasQueryFilter(c => c.GarageId == _tenantProvider.GetTenantGuid());

            modelBuilder.Entity<Mechanic>()
                .HasQueryFilter(m => m.GarageId == _tenantProvider.GetTenantGuid());

            modelBuilder.Entity<JobCard>()
                .HasQueryFilter(j => j.GarageId == _tenantProvider.GetTenantGuid());

            modelBuilder.Entity<Invoice>()
                .HasQueryFilter(i => i.GarageId == _tenantProvider.GetTenantGuid());
            
            modelBuilder.Entity<Customer>()
                .HasQueryFilter(i => i.GarageId == _tenantProvider.GetTenantGuid());
        }
    }
}
