using EcoRide.Domain;

namespace EcoRide.Application.Common.interfaces
{
    public interface ITripQueries
    {
        Task<Trip?> GetByIdAsync(Guid Id, CancellationToken cancellationToken);
    }
}
