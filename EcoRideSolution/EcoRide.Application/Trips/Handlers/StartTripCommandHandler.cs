using EcoRide.Application.Common.interfaces;
using EcoRide.Application.Trips.Commands;
using EcoRide.Domain;
using EcoRide.Domain.Factories;
using MediatR;

namespace EcoRide.Application.Trips.Handlers
{
    public class StartTripCommandHandler(ITripFactory tripFactory,
                                         ITripRepository tripRepository,
                                         IUnitWork unitWork) :IRequestHandler<StartTripCommand, Guid>
    {
        
        public async Task<Guid> Handle(StartTripCommand request, CancellationToken cancellationToken)
        {
            var location = new Location(request.Latitude, request.Longitude);

            var trip = tripFactory.CreateNewTrip(request.UserId, (VehicleType)request.VehicleType, request.Battery, location);
            
            trip.Start();

            await tripRepository.AddAsync(trip, cancellationToken);
            await unitWork.SaveChangeAsync(cancellationToken);

            return trip.Id;
        }

    }
}
