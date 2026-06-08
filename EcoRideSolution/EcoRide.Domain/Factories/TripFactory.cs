using EcoRide.Shared;

namespace EcoRide.Domain.Factories
{
    public class TripFactory : ITripFactory
    {
        public Trip CreateNewTrip(Guid userId, VehicleType vehicleType, int currentBattery, Location startLocation)
        {
            if (vehicleType == VehicleType.Premium && currentBattery < 30)
                throw new BusinessException("Los vehiculos Permium requieren al menos 30% de bateria.");

            return new Trip(Guid.NewGuid(), userId, startLocation, currentBattery, vehicleType);
        }
    }
}
