using GarageSaaS.Domain.Common;
using System;
using IMultiTenant = GarageSaaS.Domain.Common.IMultiTenant;

namespace GarageSaaS.Domain.Entities
{
    public class Mechanic : BaseEntity, IMultiTenant
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalId { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DOB { get; set; }

        // Multi-tenant
        public Guid GarageId { get; set; }

        // Constructor
        public Mechanic(string firstName, string lastName, string nationalId, string phoneNumber, DateTime dob, Guid garageId)
        {
            FirstName = firstName;
            LastName = lastName;
            NationalId = nationalId;
            PhoneNumber = phoneNumber;
            DOB = dob;
            GarageId = garageId;
        }

        private Mechanic() { }
    }
}