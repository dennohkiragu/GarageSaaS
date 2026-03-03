using GarageSaaS.Domain.Common;
using System;
using IMultiTenant = GarageSaaS.Domain.Common.IMultiTenant;

namespace GarageSaaS.Domain.Entities
{
    public class Invoice : BaseEntity, IMultiTenant
    {
        public Guid JobCardId { get; set; }
        public Guid CustomerId { get; set; }
        public decimal PartsCost { get; set; }
        public decimal LaborCost { get; set; }
        public decimal Total => PartsCost + LaborCost;
        public DateTime IssuedAt { get; set; }
        public bool IsPaid { get; set; }

        // Multi-tenant
        public Guid GarageId { get; set; }

        public Invoice(Guid jobCardId, Guid customerId, decimal partsCost, decimal laborCost, Guid garageId)
        {
            JobCardId = jobCardId;
            CustomerId = customerId;
            PartsCost = partsCost;
            LaborCost = laborCost;
            GarageId = garageId;
            IssuedAt = DateTime.UtcNow;
            IsPaid = false;
        }

        private Invoice() { }
    }
}