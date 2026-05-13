using System;

namespace Motorlink.Proyectomecanica.Models
{
    public class CrearCitaVM
    {
        public int IdCliente { get; set; }
        public int IdVehiculo { get; set; }
        public int IdTrabajador { get; set; }
        public DateTime FechaCita { get; set; }
        public string HoraCita { get; set; }
        public string Descripcion { get; set; }
        public int? IdCotizacion { get; set; }
        public string Estado { get; set; }
    }
}