namespace Motorlink.Proyectomecanica.Models
{
    public class ActualizarTrabajadorVM
    {
        public int Id { get; set; }  // id_trabajador

        public string Nombre { get; set; }

        public string ApellidoPaterno { get; set; }

        public string ApellidoMaterno { get; set; }

        public string Telefono { get; set; }
    }
}