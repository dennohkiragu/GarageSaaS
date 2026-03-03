using GarageSaaS.Domain.Common;
using System;
using IMultiTenant = GarageSaaS.Domain.Common.IMultiTenant;

namespace GarageSaaS.Domain.Entities
{
    public class JobCard : BaseEntity, IMultiTenant
    {
        public Guid CustomerId { get; set; }
        public Guid CarId { get; set; }
        public Guid MechanicId { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsCompleted { get; set; }

        // Multi-tenant
        public Guid GarageId { get; set; }

        public JobCard(Guid customerId, Guid carId, Guid mechanicId, string description, Guid garageId)
        {
            CustomerId = customerId;
            CarId = carId;
            MechanicId = mechanicId;
            Description = description;
            GarageId = garageId;
            CreatedAt = DateTime.UtcNow;
            IsCompleted = false;
        }

        private JobCard() { }
    }
}