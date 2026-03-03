using MediatR;

namespace GarageSaaS.Application.Garages.Commands.CreateGarage
{
    public class CreateGarage : IRequest<Guid>
    {
        public string Name { get; set; } = null!;
        public string Subdomain { get; set; } = null!;
        public string? LogoUrl { get; set; }
        public string? BackgroundImageUrl { get; set; }

        public CreateGarage(string name, string subdomain, string? logoUrl = null, string? backgroundImageUrl = null)
        {
            Name = name;
            Subdomain = subdomain.ToLower();
            LogoUrl = logoUrl;
            BackgroundImageUrl = backgroundImageUrl;
        }
    }
}