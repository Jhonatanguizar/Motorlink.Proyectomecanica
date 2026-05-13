namespace Motorlink.Proyectomecanica.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class CrearVehiculoVM
    {
        [Required(ErrorMessage = "El ID del cliente es requerido")]
        public int id_cliente { get; set; }

        [Required(ErrorMessage = "El ID del catálogo es requerido")]
        public int id_catalogo { get; set; }

        [Required(ErrorMessage = "La marca es requerida")]
        [StringLength(100, ErrorMessage = "La marca no puede tener más de 100 caracteres")]
        public string marca { get; set; }

        [Required(ErrorMessage = "El número de serie es requerido")]
        [StringLength(100, ErrorMessage = "El número de serie no puede tener más de 100 caracteres")]
        public string num_serie { get; set; }

        [StringLength(50, ErrorMessage = "El color no puede tener más de 50 caracteres")]
        public string color { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El kilometraje debe ser un número válido")]
        public int Kilometraje { get; set; }

        [Required(ErrorMessage = "El año es requerido")]
        [DataType(DataType.DateTime)]
        public DateTime anio { get; set; }

        [StringLength(50, ErrorMessage = "El tipo de combustible no puede tener más de 50 caracteres")]
        public string tipo_combustible { get; set; }
    }
}
