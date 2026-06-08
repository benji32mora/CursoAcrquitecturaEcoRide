using EcoRide.Application.Trips.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoRide.Application.Common.interfaces
{
    public interface ITripQueries
    {
        Task<TripDto?> GetByIdAsync(Guid Id, CancellationToken cancellationToken);
    }
}
