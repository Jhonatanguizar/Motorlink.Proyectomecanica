namespace Motorlink.Proyectomecanica.Models
{
    using System.ComponentModel.DataAnnotations;

    public class CrearClienteVM
    {
        [Required(ErrorMessage = "El correo electrónico es requerido")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
        public string Correo_electronico { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 100 caracteres")]
        public string Contrasena { get; set; }

        [Required(ErrorMessage = "El nombre completo es requerido")]
        [StringLength(150, ErrorMessage = "El nombre no puede tener más de 150 caracteres")]
        public string Nombre { get; set; }

        [Phone(ErrorMessage = "Ingrese un número de teléfono válido")]
        public string Telefono { get; set; }

        [StringLength(255, ErrorMessage = "La dirección no puede tener más de 255 caracteres")]
        public string Direccion { get; set; }
    }

    public class ActualizarClienteVM
    {
        public int Id { get; set; }

        [StringLength(150, ErrorMessage = "El nombre no puede tener más de 150 caracteres")]
        public string Nombre_completo { get; set; }

        [Phone(ErrorMessage = "Ingrese un número de teléfono válido")]
        public string Telefono { get; set; }

        [StringLength(255, ErrorMessage = "La dirección no puede tener más de 255 caracteres")]
        public string Direccion { get; set; }
    }
}
