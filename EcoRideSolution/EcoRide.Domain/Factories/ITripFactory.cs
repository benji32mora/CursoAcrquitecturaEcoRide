namespace EcoRide.Domain.Factories
{
    public interface ITripFactory
    {
        Trip CreateNewTrip(Guid userId, VehicleType vehicleType, int currentBattery, Location startLocation);

    }
}
