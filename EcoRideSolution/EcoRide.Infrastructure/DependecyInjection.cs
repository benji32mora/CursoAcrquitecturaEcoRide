using EcoRide.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EcoRide.Infrastructure
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddInfrastructuraServices(this IServiceCollection services, IHostApplicationBuilder builder)
        {
            //aqui registraremos EF Core, cosmo DB, dapper, etc.
            //ejemplo: services.AddScoped<ITripFactory, TripFactory>();

            //builder.AddSqlServerDbContext<EcoRideDBContext>("EcoRideSqlDB");
            //services.AddDbContext<EcoRideDBContext>(options => { options.UseSqlServer("EcoRideSqlDB"); });

            return services;
        }
    }
}
