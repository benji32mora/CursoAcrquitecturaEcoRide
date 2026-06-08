using Microsoft.Extensions.DependencyInjection;

namespace EcoRide.Application
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            //aqui registraremos Handlers de CQRS, validadores, etc.
            //ejemplo: services.AddScoped<ITripServices, TripServices>();

            return services;
        }
    }
}
