using EcoRide.Application.Common.IntegrationEvents;
using EcoRide.Application.Common.interfaces;
using MassTransit;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using StackExchange.Redis;
using System.Text.Json;

namespace EcoRide.Application.Trips.Consumers
{
    public class TripStartedCosumer : IConsumer<TripStartedIntegrationEvent>
    {
        private readonly ILogger<TripStartedCosumer> _logger;
        //private readonly IInboxService _inboxService;
        private readonly IMongoCollection<Dictionary<string, object>> _auditCollection;
        private readonly IConnectionMultiplexer _redis;

        public TripStartedCosumer( ILogger<TripStartedCosumer> logger, IMongoClient mongoClient, IConnectionMultiplexer redis)
        {
            _logger = logger;
            _redis = redis;
            //_inboxService = inboxService;

            //1 Apuntamos exactamente a la base de datos que configure en tu apphost
            var database = mongoClient.GetDatabase("EcoRideNoSqlDb");

            //2 defiimos la coleccion (tabla NoSql) que actuara como log de auditoria
            _auditCollection = database.GetCollection<Dictionary<string, object>>("trips_audit_logs");

        }

        public async Task Consume(ConsumeContext<TripStartedIntegrationEvent> context)
        {
            var message = context.Message;

            var messageId = context.MessageId ?? Guid.NewGuid();

            _logger.LogInformation("[INBOX] Validando idempotencia para el mensaje {MessageId}..", messageId);

            var jsonPayload = JsonSerializer.Serialize(message);

            var auditlog = new Dictionary<string, object>
            {
                { "EventId", (context.MessageId ?? Guid.NewGuid()).ToString()},
                { "TripId", message.TripId.ToString()},
                { "UserId", message.UserId.ToString()},
                { "Action", "TRIP_STARTED_LOG"},
                { "Payload", jsonPayload},
                { "Timestamp", DateTime.UtcNow}
            };

            await _auditCollection.InsertOneAsync(auditlog);
            _logger.LogInformation("[MONGODB SUCCESS] Log de auditoria persistido de forma segura en EcoRideNoSqlDb.");

            try
            {
                var redisDB = _redis.GetDatabase();
                string cacheKey = "trips:audit:logs:limit:5";

                await redisDB.KeyDeleteAsync(cacheKey);
                _logger.LogWarning("[REDIS INVALIDATION] Cache de lectura removida debido a nuevos datos.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al intentar invalidar la cache de redis.");
            }

            //var alreadyProcessed = await _inboxService.HasBeenProcessedAsync(messageId, context.CancellationToken);

            //if (alreadyProcessed)
            //{
            //    _logger.LogWarning("[INBOX] !Idempotencia Activada! El mensaje {MessageID} ta fue procesado. Ignorando para evitar duplicidad", messageId);
            //    return;
            //}

            //_logger.LogInformation("[TRADITIONAL RABBITMQ] !Menjsae recibido desde el puerto 5672!");
            //_logger.LogInformation("IoT: Enviando se;al satelital de desbloqueo al vehiculo {vehivle}", message.VehicleType);
            //_logger.LogWarning("FINANZAS: Tarjeta del usuario {UserId} verificada.", message.UserId);

            await Task.CompletedTask;
        }
    }
}
