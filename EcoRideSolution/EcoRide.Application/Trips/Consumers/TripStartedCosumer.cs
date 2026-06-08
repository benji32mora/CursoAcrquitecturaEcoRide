using EcoRide.Application.Common.IntegrationEvents;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace EcoRide.Application.Trips.Consumers
{
    public class TripStartedCosumer : IConsumer<TripStartedIntegrationEvent>
    {
        private readonly ILogger<TripStartedCosumer> _logger;

        public TripStartedCosumer(ILogger<TripStartedCosumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<TripStartedIntegrationEvent> context)
        {
            var message = context.Message;
            _logger.LogInformation("[TRADITIONAL RABBITMQ] !Menjsae recibido desde el puerto 5672!");
            _logger.LogInformation("IoT: Enviando se;al satelital de desbloqueo al vehiculo {vehivle}", message.VehicleType);
            _logger.LogWarning("FINANZAS: Tarjeta del usuario {UserId} verificada.", message.UserId);

            await Task.CompletedTask;
        }
    }
}
