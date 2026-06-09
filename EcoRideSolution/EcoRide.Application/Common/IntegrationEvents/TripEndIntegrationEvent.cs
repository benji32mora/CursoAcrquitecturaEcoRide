namespace EcoRide.Application.Common.IntegrationEvents
{
    public record TripEndIntegrationEvent(
        Guid TripId,
        Guid UserId,
        DateTime OccurredOn
    );
}
