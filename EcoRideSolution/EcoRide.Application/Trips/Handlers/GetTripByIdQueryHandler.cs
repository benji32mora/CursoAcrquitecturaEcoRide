using EcoRide.Application.Common.interfaces;
using EcoRide.Application.Trips.Queries;
using EcoRide.Domain;
using MediatR;

namespace EcoRide.Application.Trips.Handlers
{
    public class GetTripByIdQueryHandler(ITripQueries tripQueries) : IRequestHandler<GetTripByIdQuery, Trip?>
    {

        public async Task<Trip> Handle(GetTripByIdQuery request, CancellationToken cancellationToken)
        {
            return await tripQueries.GetByIdAsync(request.Id, cancellationToken);
        }

    }
}
