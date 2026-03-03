using GarageSaaS.Domain.Common;
using System;
using IMultiTenant = GarageSaaS.Domain.Common.IMultiTenant;

namespace GarageSaaS.Domain.Entities
{
    public class Car : BaseEntity, IMultiTenant
    {
        public string LicensePlate { get; set; }
        public string Model { get; set; }
        public Guid CustomerId { get; set; }

        // Multi-tenant
        public Guid GarageId { get; set; }

        // Constructor
        public Car(string licensePlate, string model, Guid customerId, Guid garageId)
        {
            LicensePlate = licensePlate;
            Model = model;
            CustomerId = customerId;
            GarageId = garageId;
        }

        private Car() { }
    }
}