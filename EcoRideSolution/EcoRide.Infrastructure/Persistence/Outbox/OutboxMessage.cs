using System;
using System.Collections.Generic;
using System.Text;

namespace EcoRide.Infrastructure.Persistence.Outbox
{
    public class OutboxMessage
    {
        public Guid Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime OcurredOnUtc { get; set; }
        public DateTime? ProcessedOnUtc { get; set; }
        public string Error { get; set; } = string.Empty;
    }
}
