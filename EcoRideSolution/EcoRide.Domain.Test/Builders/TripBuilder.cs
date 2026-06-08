using EcoRide.Domain.Factories;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace EcoRide.Domain.Test.Builders
{
    public class TripBuilder
    {

        private Guid id = Guid.NewGuid();
        private Guid userId = Guid.NewGuid();
        private Location startLocation = new Location( 4.6097, -74.0817);
        private int batteryPorcentage = 80;
        private VehicleType vehicleType = VehicleType.Standar;

        public TripBuilder WithLowBattery() { batteryPorcentage = 10; return this; }
        public TripBuilder WithBattery(int battery) { batteryPorcentage = battery; return this; }
        TripFactory d = new TripFactory();
        public Trip Build() => d.CreateNewTrip(userId, vehicleType, batteryPorcentage, startLocation);

    }
}
