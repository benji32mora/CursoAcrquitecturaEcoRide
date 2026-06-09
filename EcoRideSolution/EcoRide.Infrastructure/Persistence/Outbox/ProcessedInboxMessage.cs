using System;
using System.Collections.Generic;
using System.Text;

namespace EcoRide.Infrastructure.Persistence.Outbox
{
    public class ProcessedInboxMessage
    {
        public Guid Id { get; set; }
        
        public string MessageType { get; set; } = string.Empty;

        public DateTime ProcessedOnUtc { get; set; }
    }
}
