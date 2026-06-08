using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoRide.Domain
{
    public record TripStartedDomainEvent(Guid TripId, Guid UserId, string VehicleType) : INotification;
    
}
