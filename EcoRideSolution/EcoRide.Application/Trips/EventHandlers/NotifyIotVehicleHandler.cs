using EcoRide.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EcoRide.Application.Trips.EventHandlers
{
    public class NotifyIotVehicleHandler : INotificationHandler<TripStartedDomainEvent>
    {

        private readonly ILogger<NotifyIotVehicleHandler> _logger;

        public NotifyIotVehicleHandler(ILogger<NotifyIotVehicleHandler> logger)
        { 
            _logger = logger;
        }

        public Task Handle(TripStartedDomainEvent notification, CancellationToken cancellationToken)
        { 
            _logger.LogInformation("[Modulo IoT] Desbloqueando hardware del behiculo tipo {VehicleType}. TripId: {TripId}",
                notification.VehicleType, notification.TripId);

            return Task.CompletedTask;
        }

    }
}
