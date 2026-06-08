using EcoRide.Domain.Test.Builders;
using EcoRide.Shared;

namespace EcoRide.Domain.Test
{
    public class TripTest
    {
        [Fact]
        public void Start_ShouldThrowExceptio_WhenBatteryIsLessThen15Percent()
        {
            var trip = new TripBuilder().WithLowBattery().Build();
            var exec = Assert.Throws<BusinessException>(() => trip.Start());
            Assert.Equal("No se puede iniciar el viaje: Bateria insuficiente.", exec.Message);
        }

        [Fact]
        public void Start_ShouldChangeStatusToActive_WhenBatteryIsSufficient()
        {
            var trip = new TripBuilder().WithBattery(50).Build();
            trip.Start();
            Assert.Equal("Active", trip.Status);
        }
    }
}
