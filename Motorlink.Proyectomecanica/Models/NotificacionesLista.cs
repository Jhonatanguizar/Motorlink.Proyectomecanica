using System.Collections;
using System.Collections.Generic;

namespace Motorlink.Proyectomecanica.Models
{
    public class NotificacionesLista : IEnumerable<sp_ObtenerNotificacionesUsuario_Result>
    {
        public List<sp_ObtenerNotificacionesUsuario_Result> Notificaciones { get; set; }
        = new List<sp_ObtenerNotificacionesUsuario_Result>();
        public int TotalRegistros => Notificaciones.Count;
        public IEnumerator<sp_ObtenerNotificacionesUsuario_Result> GetEnumerator()
        {
            return Notificaciones.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}