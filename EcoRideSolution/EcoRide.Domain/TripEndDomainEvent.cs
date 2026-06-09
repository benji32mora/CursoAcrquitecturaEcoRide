using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoRide.Domain
{
    public record TripEndDomainEvent(Guid TripId, Guid UserId, string Estado) : INotification;
    
}
