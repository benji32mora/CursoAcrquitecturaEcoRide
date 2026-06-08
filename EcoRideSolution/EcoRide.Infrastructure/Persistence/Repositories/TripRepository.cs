using EcoRide.Application.Common.interfaces;
using EcoRide.Domain;

namespace EcoRide.Infrastructure.Persistence.Repositories
{
    public class TripRepository(EcoRideDBContext context) : ITripRepository
    {

        public async Task AddAsync(Trip trip,CancellationToken cancellationToken)
        { 
            await context.Trips.AddAsync(trip, cancellationToken);
        }

        public Task<Trip?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        { 
            throw new NotImplementedException();
        }
    }
}
