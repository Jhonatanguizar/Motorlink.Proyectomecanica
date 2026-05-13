using System.Collections;
using System.Collections.Generic;

namespace Motorlink.Proyectomecanica.Models
{
    public class TrabajadoresLista : IEnumerable<vertrabajadores_Result>
    {
        public List<vertrabajadores_Result> Trabajadores { get; set; }
       = new List<vertrabajadores_Result>();
        public int TotalRegistros => Trabajadores.Count;
        public IEnumerator<vertrabajadores_Result> GetEnumerator()
        {
            return Trabajadores.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}