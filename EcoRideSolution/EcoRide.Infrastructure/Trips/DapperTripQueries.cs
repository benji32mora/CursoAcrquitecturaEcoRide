using EcoRide.Application.Common.interfaces;
using EcoRide.Application.Trips.Queries;
using System.Data;
using Dapper;

namespace EcoRide.Infrastructure.Trips
{
    public class DapperTripQueries(IDbConnection connection) : ITripQueries
    {
        public async Task<TripDto?> GetByIdAsync(Guid id, CancellationToken cancellation)
        {
            const string sql = @"
                SELECT
                Id,
                UserId,
                Status,
                BatteryPorcentage
                FROM Trips
                WHERE Id = @Id";

            return await connection.QueryFirstOrDefaultAsync<TripDto>(sql, new { Id = id });
        }

    }
}
