using GarageSaaS.Domain.Common;
using System;

namespace GarageSaaS.Domain.Entities
{
    public class Customer : BaseEntity, IMultiTenant
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        // Multi-tenant
        public Guid GarageId { get; set; }

        // Constructor
        public Customer(string firstName, string lastName, string email, string phoneNumber, Guid garageId)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            GarageId = garageId;
        }

        private Customer() { }
    }
}