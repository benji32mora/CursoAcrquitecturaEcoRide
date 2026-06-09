using MediatR;

namespace EcoRide.Application.Trips.Commands
{
    public record EndTripCommand(Guid Id) 
        : IRequest<Guid>;
}
