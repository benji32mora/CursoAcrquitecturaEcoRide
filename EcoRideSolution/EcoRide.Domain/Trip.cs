using EcoRide.Shared;
using MediatR;
using System.Text.Json.Serialization;

namespace EcoRide.Domain
{
    public class Trip
    {
        [JsonInclude]
        public Guid Id { get; private set; }
        [JsonInclude]
        public Guid UserId { get; private set; }
        [JsonInclude]
        public string Status { get; set; } = "Create";
        [JsonInclude]
        public Location CurrentLocation { get; private set; }
        [JsonInclude]
        public int BatteryPorcentage { get; private set; }
        [JsonInclude]
        public VehicleType Vehicle { get; private set; }

        [JsonIgnore]
        private readonly List<INotification> _domainEvents =  new();
        [JsonIgnore]
        public IReadOnlyCollection<INotification> DomainEvents => _domainEvents.AsReadOnly();

        public void ClearDomainEvents()=> _domainEvents.Clear();

        [JsonConstructor]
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

        public void EndTrip()
        {
            //El dominio no ejecuta acciones externas, solo registra que el hito sucedio.
            _domainEvents.Add(new TripEndDomainEvent(
                Id,
                UserId,
                "Fin"
            ));
        }

    }

}
