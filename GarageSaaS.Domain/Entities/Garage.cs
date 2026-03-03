using GarageSaaS.Domain.Common;
using System;

namespace GarageSaaS.Domain.Entities
{
    public class Garage : BaseEntity
    {
        public string Name { get; private set; }
        public string Subdomain { get; private set; }
        public string? LogoUrl { get; private set; }
        public string? BackgroundImageUrl { get; private set; }

        private Garage() { } // EF Core

        public Garage(string name, string subdomain, string? logoUrl = null, string? backgroundImageUrl = null)
        {
            Name = name;
            Subdomain = subdomain.ToLower();
            LogoUrl = logoUrl;
            BackgroundImageUrl = backgroundImageUrl;
        }
    }
}