using System.ComponentModel.DataAnnotations;

namespace Motorlink.Proyectomecanica.Models
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Correo { get; set; }
        [Required]
        public string Password { get; set; }
    }
}