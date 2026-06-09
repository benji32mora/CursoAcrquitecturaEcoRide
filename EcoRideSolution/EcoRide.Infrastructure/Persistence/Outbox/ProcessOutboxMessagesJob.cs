using EcoRide.Application.Common.IntegrationEvents;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;

namespace EcoRide.Infrastructure.Persistence.Outbox
{
    public class ProcessOutboxMessagesJob : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger _logger;
        private readonly IConnectionMultiplexer _redis;

        public ProcessOutboxMessagesJob(IServiceProvider serviceProvider, ILogger<ProcessOutboxMessagesJob> logger,
                                        IConnectionMultiplexer redis)
        { 
            _serviceProvider = serviceProvider;
            _logger = logger;
            _redis = redis;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("[WORKER] Escudo de redis activado, esperando señales de trabajo");
            var db = _redis.GetDatabase(0);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {

                    //Verificamos si existe la llave que indica que hay trabajos pendientes
                    var hasSingal = await db.KeyExistsAsync("outbox_work_signal");


                    if (!hasSingal)
                    {
                    //si hay señal en redis, el worker descansa sin tocar Sql Server jamas.
                        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                        continue;
                    }

                    //Si hay una señal, la removeremos en la lista y procedemos a procesar Sql server
                    await db.ListLeftPopAsync("outbox_work_signal");

                    _logger.LogWarning("[REDIS SGNAL] !Señal detectada! despertando preocesador de Sql Server.");

                    using var scope = _serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<EcoRideDBContext>();
                    var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

                    ////como este servicio corre como singleton, creamos un scope para usar el Dbcontext (Scope)
                    //using var scope = _serviceProvider.CreateScope();
                    //var context = scope.ServiceProvider.GetRequiredService<EcoRideDBContext>();
                    //var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

                    //1 buscamos los 20 mensajes mas bviejos que no hayan sido procesados aun
                    var pendingMessges = await context.OutboxMessages
                        .Where(m => m.ProcessedOnUtc == null)
                        .OrderBy(m => m.OcurredOnUtc)
                        .Take(20)
                        .ToListAsync(stoppingToken);

                    if (pendingMessges.Count != 0)
                    {
                        _logger.LogInformation("Outbox: Detectados {Count} mensajes listo para despachar.", pendingMessges.Count);

                        foreach (var message in pendingMessges)
                        {
                            try
                            {
                                //2 Deserializamos el json de vuelta a nuestro record original
                                if (message.Type == nameof(TripStartedIntegrationEvent))
                                {
                                    var eventData = JsonSerializer.Deserialize<TripStartedIntegrationEvent>(message.Content);
                                    if (eventData != null)
                                    {
                                        //3 lo publicamos formalmente al puero 5672 de RabbitMQ
                                        await publishEndpoint.Publish(eventData, stoppingToken);
                                        _logger.LogWarning("Outbox: notificado en cola " + message.Id.ToString());
                                    }
                                }

                                //4 Marcamos como procesado con la hora actual si todo salio bien
                                message.ProcessedOnUtc = DateTime.UtcNow;

                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Error procesando el mensaje Outbox {Id}", message.Id);
                                message.Error = ex.Message;// guardamos el error para auditoria sin romper el ciclo
                            }
                        }

                        await context.SaveChangesAsync(stoppingToken);

                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Falla critica en el bucle del Outbox worker.");                    
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
