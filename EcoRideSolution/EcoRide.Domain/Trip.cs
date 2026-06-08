using EcoRide.Shared;
using MediatR;

namespace EcoRide.Domain
{
    public class Trip
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string Status { get; private set; } = "Create";
        public Location CurrentLocation { get; private set; }
        public int BatteryPorcentage { get; private set; }
        public VehicleType Vehicle { get; private set; }
        
        private readonly List<INotification> _domainEvents =  new();

        public IReadOnlyCollection<INotification> DomainEvents => _domainEvents.AsReadOnly();

        public void ClearDomainEvents()=> _domainEvents.Clear();

        protected Trip() { }
        
        internal Trip(Guid id, Guid userId, Location startLocation, int battery, VehicleType vehicle)
        {
            Id = id;
            UserId = userId;
            CurrentLocation = startLocation;
            BatteryPorcentage = battery;
            Vehicle = vehicle;
        }

        public void Start()
        {
            if (BatteryPorcentage < 15)
            {
                throw new BusinessException("No se puede iniciar el viaje: Bateria insuficiente.");
            }
            Status  = "Active";

            //El dominio no ejecuta acciones externas, solo registra que el hito sucedio.
            _domainEvents.Add(new TripStartedDomainEvent(
                Id,
                UserId,
                Vehicle.ToString()
            ));
        }
    }

}
