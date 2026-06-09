using EcoRide.Application.Common.interfaces;
using EcoRide.Domain;
using EcoRide.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Text.Json;

namespace EcoRide.Infrastructure.Persistence
{
    public class UnitWork : IUnitWork
    {
		private readonly EcoRideDBContext _context;
		private readonly IConnectionMultiplexer _redis;
        //private readonly IPublishEndpoint _publishEndpoint;

        public UnitWork(EcoRideDBContext context, IConnectionMultiplexer redis)//IPublishEndpoint publishEndpoint)
        {
            _context = context;
			_redis = redis;
            //_publishEndpoint = publishEndpoint;
        }

        public async Task<int> SaveChangeAsync(CancellationToken cancellationToken)
        {
			try
			{
				//1 Buscamos todas las entidades de tipo Trip que acumularon eventos dedominio
				var entitiesWithEvents = _context.ChangeTracker.Entries<Trip>()
					.Select(e => e.Entity)
					.Where(e => e.DomainEvents != null && e.DomainEvents.Any())
					.ToList();

				//2 Mapeamos los evento de dominio a eventos deintegracion
                var integrationEvents = entitiesWithEvents.SelectMany(e => e.DomainEvents).ToList();

                //var domainEvents = entitiesWithEvents.SelectMany(e => e.DomainEvents).ToList();
				//3 Limpiamis las colas de eventos de las entidades para evitar duplicados
				entitiesWithEvents.ForEach(e => e.ClearDomainEvents());

				//4 Convertimos los eventos de integracion en registros de la tabla outbolx
				foreach (var integracionEvent in integrationEvents)
				{
					var outboxMessage = new OutboxMessage
					{
						Id = Guid.NewGuid(),
						Type = integracionEvent.GetType().Name,
						Content = JsonSerializer.Serialize(integracionEvent),
						OcurredOnUtc = DateTime.UtcNow,
						ProcessedOnUtc = null //queda marcado como pendiente
					};

					await _context.OutboxMessages.AddAsync(outboxMessage, cancellationToken);
				}

				//1 Primero garantizamos la persistencia transacciona en Sql Server

				int result = await _context.SaveChangesAsync(cancellationToken);

				//si la escritura en SQL fue exitosa, notificamos al worker
				if (result > 0)
				{
					var db = _redis.GetDatabase();
					await db.ListRightPushAsync("outbox_work_signal", "new_message");
				}

				//var result = await _context.SaveChangesAsync(cancellationToken);
				//var result = await _context.SaveChangesAsync();

				//foreach (var integrationEvent in integrationEvents)
				//{
				//	await _publishEndpoint.Publish(integrationEvent, cancellationToken);
				//}

				//return await _context.SaveChangesAsync(cancellationToken);
				return result;
			}
			catch (DbUpdateException ex)
			{
				var mensajeInterno = ex.InnerException?.Message;

				System.Diagnostics.Debug.WriteLine($"======ERROR REAL de BD: {mensajeInterno}======");
				throw;
			}
        }
    }
}
