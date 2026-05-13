namespace Motorlink.Proyectomecanica.Models
{
    public class CrearTrabajadorVM
    {
        public string CorreoElectronico { get; set; }

        public string Contrasena { get; set; }

        public string Nombre { get; set; }

        public string ApellidoPaterno { get; set; }

        public string ApellidoMaterno { get; set; }

        public string IdTipoCargo { get; set; }

        public decimal Pago { get; set; }

        public string Telefono { get; set; }
    }
}