using EcoRide.Domain;

namespace EcoRide.Application.Common.interfaces
{
    public interface ITripRepository
    {
        Task AddAsync(Trip trip, CancellationToken cancellationToken);

        Task<Trip?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    }
}
