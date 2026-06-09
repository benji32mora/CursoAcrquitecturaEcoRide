using EcoRide.Application.Common.interfaces;
using EcoRide.Application.Trips.Commands;
using EcoRide.Domain.Factories;
using MediatR;

namespace EcoRide.Application.Trips.Handlers
{
    public class EndTripCommandHandler(ITripFactory tripFactory,
                                       ITripRepository tripRepository,
                                       ITripQueries tripQueries,
                                       IUnitWork unitWork) :IRequestHandler<EndTripCommand, Guid>
    {
        
        public async Task<Guid> Handle(EndTripCommand request, CancellationToken cancellationToken)
        {
            var readTrip = await tripQueries.GetByIdAsync(request.Id, cancellationToken);

            if (readTrip == null)
            {
                throw new KeyNotFoundException($"no se encontro el viaje id {request.Id}");
            }

            readTrip.EndTrip();

            readTrip.Status = "Finalizado";

            await tripRepository.Update(readTrip, cancellationToken);
            await unitWork.SaveChangeAsync(cancellationToken);

            return readTrip.Id;
        }

    }
}
