namespace EcoRide.Application.Common.IntegrationEvents
{
    public record TripStartedIntegrationEvent(
        Guid TripId,
        Guid UserId,
        string VehicleType,
        DateTime OccurredOn
    );
}
