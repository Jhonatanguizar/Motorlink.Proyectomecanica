namespace Motorlink.Proyectomecanica.Models
{
    public class VerTrabajadoresVM
    {
        public int IdTrabajador { get; set; }
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string IdTipoCargo { get; set; }
        public decimal Pago { get; set; }
        public string Telefono { get; set; }
        public int? IdEspecialidad { get; set; }
        public bool Activo { get; set; }
        public int? IdSucursal { get; set; }
    }
}