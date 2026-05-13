using System.ComponentModel.DataAnnotations;

namespace Motorlink.Proyectomecanica.Models
{
    public class verservicios
    {
        public int id_servicio { get; set; }

        [Required(ErrorMessage = "El nombre del servicio es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre no puede exceder 150 caracteres.")]
        [Display(Name = "Nombre del servicio")]
        public string nombre_servicio { get; set; }

        [Display(Name = "Descripción")]
        public string descripcion { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 999999.99, ErrorMessage = "Ingrese un precio válido.")]
        [Display(Name = "Precio")]
        public decimal precio { get; set; }

        [Display(Name = "Tiempo estimado (minutos)")]
        public int? TiempoEstimado { get; set; }

        [Display(Name = "Activo")]
        public string estatus { get; set; }
    }
}