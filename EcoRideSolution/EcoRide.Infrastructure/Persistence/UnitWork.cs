using EcoRide.Application.Common.IntegrationEvents;
using EcoRide.Application.Common.interfaces;
using EcoRide.Domain;
using EcoRide.Infrastructure.Persistence.Outbox;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EcoRide.Infrastructure.Persistence
{
    public class UnitWork : IUnitWork
    {
		private readonly EcoRideDBContext _context;
		private readonly IPublishEndpoint _publishEndpoint;

		public UnitWork(EcoRideDBContext context, IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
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
                var integrationEvents = entitiesWithEvents.SelectMany(e => e.DomainEvents)
                .OfType<TripStartedDomainEvent>()
                .Select(domainEvent => new TripStartedIntegrationEvent(
                    domainEvent.TripId,
                    domainEvent.UserId,
                    domainEvent.VehicleType,
                    DateTime.UtcNow
                ))
                .ToList();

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

				//var result = await _context.SaveChangesAsync(cancellationToken);
                //var result = await _context.SaveChangesAsync();

                //foreach (var integrationEvent in integrationEvents)
				//{
				//	await _publishEndpoint.Publish(integrationEvent, cancellationToken);
				//}

				return await _context.SaveChangesAsync(cancellationToken);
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
