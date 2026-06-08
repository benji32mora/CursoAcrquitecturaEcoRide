using EcoRide.Application.Trips.Commands;
using FluentValidation;

namespace EcoRide.Application.Validators
{
    public class CreateTripRequestValidator : AbstractValidator<StartTripCommand>
    {

        public CreateTripRequestValidator() 
        {
            RuleFor(x => x.UserId).NotEmpty().WithMessage("El identificador es obligatorio.");
            RuleFor(x => x.Latitude).InclusiveBetween(-90,90).WithMessage("La Latitude debe estar comprendida entre -90 y 90 grados.");
            RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).WithMessage("La Longitud debe estar comprendida entre -180 y 180 grados.");
            RuleFor(x => x.Battery).InclusiveBetween(0, 100).WithMessage("El porcentaje de bateria debe ser un rango entre 0 y 100.");
            RuleFor(x => x.VehicleType).InclusiveBetween(1, 3).WithMessage("El tipo de vehiculo ingresado no es valido para EcoRide.");

        }
        
    }
}
