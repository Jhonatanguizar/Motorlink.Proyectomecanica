using System.ComponentModel.DataAnnotations;

namespace Motorlink.Proyectomecanica.Models
{
    public class ClientesViewModel
    {
        [Required]
        public string Nombre { get; set; }
        [Required]
        [EmailAddress]
        public string Correo { get; set; }
        [Required]
        public string Password { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
    }
}