using Dapper;
using EcoRide.Application.Common.interfaces;
using EcoRide.Domain;
using StackExchange.Redis;
using System.Data;
using System.Text.Json;

namespace EcoRide.Infrastructure.Trips
{
    public class DapperTripQueries(IDbConnection connection, IConnectionMultiplexer redis) : ITripQueries
    {
        public async Task<Trip?> GetByIdAsync(Guid id, CancellationToken cancellation)
        {

            var redisDb = redis.GetDatabase();
            string cacheKey = $"trips/{id}";

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var cachedTrip = await redisDb.StringGetAsync(cacheKey);

            if (cachedTrip.HasValue)
            {
                return JsonSerializer.Deserialize<Trip>(cachedTrip.ToString(), jsonOptions);
            }

            const string sql = @"
                SELECT
                Id,
                UserId,
                Status,
                BatteryPorcentage,
                StartLatitude as Latitude,
                StartLongitude as Longitude
                FROM Trips
                WHERE Id = @Id";

            var trips = await connection.QueryAsync<Trip, Location, Trip>(
                sql,
                (trip, location) =>
                {
                    typeof(Trip)
                        .GetProperty(nameof(Trip.CurrentLocation))?
                        .SetValue(trip, location);
                    return trip;
                },
                new {Id= id },
                splitOn: "Latitude"
            );

            var tripFromDb = trips.FirstOrDefault();

            if (tripFromDb is not null)
            { 
                //forzamos la serialiacion dinamica usando el tipo explicito en caliente (opcion B)
                var serializedTrip = JsonSerializer.Serialize(tripFromDb, tripFromDb.GetType(), jsonOptions);

                //almacenamos el json string en memoria Ram con un TTL prudente de 10 minutos
                await redisDb.StringSetAsync(cacheKey, serializedTrip, TimeSpan.FromMinutes(10));
            }

            //return await connection.QueryFirstOrDefaultAsync<Trip>(sql, new { Id = id });
            return trips.FirstOrDefault();
        }

    }
}
