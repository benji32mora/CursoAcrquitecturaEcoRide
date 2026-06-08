using MediatR;

namespace EcoRide.Application.Trips.Commands
{
    public record StartTripCommand(Guid UserId, double Latitude, double Longitude, int Battery, int VehicleType) 
        : IRequest<Guid>;
}
