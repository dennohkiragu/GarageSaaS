using MediatR;

namespace GarageSaaS.Application.Garages.Commands.CreateGarage
{
    public class CreateGarageCommand : IRequest<Guid>
    {
        public string Name { get; set; } = null!;
        public string Subdomain { get; set; } = null!;
        public string? LogoUrl { get; set; }
        public string? BackgroundImageUrl { get; set; }

        public CreateGarageCommand(string name, string subdomain, string? logoUrl = null, string? backgroundImageUrl = null)
        {
            Name = name;
            Subdomain = subdomain.ToLower();
            LogoUrl = logoUrl;
            BackgroundImageUrl = backgroundImageUrl;
        }
    }
}