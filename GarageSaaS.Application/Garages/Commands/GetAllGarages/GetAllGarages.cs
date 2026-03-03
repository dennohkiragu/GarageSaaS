using GarageSaaS.Domain.Entities;
using MediatR;
using System.Collections.Generic;

namespace GarageSaaS.Application.Garages.Queries.GetAllGarages
{
    public record GetAllGaragesQuery 
        : IRequest<List<Garage>>;
}