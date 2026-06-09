using EcoRide.Domain;
using MediatR;

namespace EcoRide.Application.Trips.Queries
{
    public record GetTripByIdQuery(Guid Id) : IRequest<Trip?>;

    //public record TripDto(Guid Id, Guid UserId, string Status, int BaterryPercentage);

}
