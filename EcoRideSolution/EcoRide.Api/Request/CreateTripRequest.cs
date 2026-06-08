using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EcoRide.Api.Request
{
/// <summary>
/// Representa la solicitud para iniciar un viaje
/// </summary>
    public record CreateTripRequest(
        ///<value>ID unico del usuario que solicita el servicio</value>
        Guid UserId,
        ///<value>Coordena de latitud inicial</value>
        double Latitude,
        ///<value>Coordena de longitud inicial</value>
        double Longitude,
        ///<value>Descripcion </value>
        [Required]
        [Range(-90,90) ]
        [Description("Cordenada de latitud decimal donde se encuentrael vehiculo.")]
        ///<value>Porcentaje de bateria del vehiculo</value>
        int Battery,
        ///<value>Tipo de Vehiculo</value>
        int VehicleType
    );
}
