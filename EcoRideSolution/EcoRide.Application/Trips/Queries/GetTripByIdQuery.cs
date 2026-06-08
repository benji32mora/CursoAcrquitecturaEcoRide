using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoRide.Application.Trips.Queries
{
    public record GetTripByIdQuery(Guid Id) : IRequest<TripDto?>;

    public record TripDto(Guid Id, Guid UserId, string Status, int BaterryPercentage);

}
