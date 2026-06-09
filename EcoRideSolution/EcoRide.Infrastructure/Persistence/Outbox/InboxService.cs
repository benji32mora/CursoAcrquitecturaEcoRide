using EcoRide.Application.Common.interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoRide.Infrastructure.Persistence.Outbox
{

    public class InboxService : IInboxService
    {
        private readonly EcoRideDBContext _context;

        public InboxService(EcoRideDBContext context)
        {
            _context = context;
        }

        public async Task<bool> HasBeenProcessedAsync(Guid messageId, CancellationToken cancellationToken = default)
        {
            //1 Revisamos si ya existe el mensaje
            var alreadyProcessed = await _context.ProcessedInboxMessages.AnyAsync(m=> m.Id== messageId, cancellationToken);

            if(alreadyProcessed)
            {
                return true;
            }

            //2 si no existe los registramos de inmediato en la misma transaccion
            var inboxRecord = new ProcessedInboxMessage
            {
                Id = messageId,
                MessageType = "TripStartedIntegrationEvent",
                ProcessedOnUtc = DateTime.UtcNow
            };

            await _context.ProcessedInboxMessages.AddAsync(inboxRecord, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return false;

        }
    }
}
