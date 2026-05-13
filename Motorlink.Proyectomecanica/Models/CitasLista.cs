using System.Collections;
using System.Collections.Generic;

namespace Motorlink.Proyectomecanica.Models
{
    public class CitasLista : IEnumerable
    {

        public List<sp_ObtenerCitasPorFecha_Result> Citas { get; set; }
        = new List<sp_ObtenerCitasPorFecha_Result>();
        public int TotalRegistros => Citas.Count;
        public IEnumerator<sp_ObtenerCitasPorFecha_Result> GetEnumerator()
        {
            return Citas.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }


    }
}