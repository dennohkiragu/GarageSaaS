using GarageSaaS.Domain.Common;

namespace GarageSaaS.Domain.Entities
{
    public class User : BaseEntity, IMultiTenant
    {
        public Guid GarageId { get;  set; }
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string Role { get; private set; }

        private User() { } // EF Core

        public User(Guid garageId, string fullName, string email, string passwordHash, string role)
        {
            GarageId = garageId;
            FullName = fullName;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
        }
    }
}