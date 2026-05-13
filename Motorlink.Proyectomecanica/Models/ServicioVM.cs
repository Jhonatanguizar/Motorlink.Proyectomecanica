namespace Motorlink.Proyectomecanica.Models
{
    using System.ComponentModel.DataAnnotations;

    public class CrearServicioVM
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(150, ErrorMessage = "El nombre no puede tener más de 150 caracteres")]
        public string nombre { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede tener más de 500 caracteres")]
        public string descripcion { get; set; }

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal precio { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El tiempo estimado debe ser válido")]
        public int tiempoest { get; set; }
    }

    public class ActualizarServicioVM
    {
        public int id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(150, ErrorMessage = "El nombre no puede tener más de 150 caracteres")]
        public string nombre { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede tener más de 500 caracteres")]
        public string des { get; set; }

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal precio { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El tiempo estimado debe ser válido")]
        public int tiempo { get; set; }

        public bool activo { get; set; }
    }
}
