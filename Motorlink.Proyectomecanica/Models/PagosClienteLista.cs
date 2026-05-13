using System.Collections;
using System.Collections.Generic;

namespace Motorlink.Proyectomecanica.Models
{
    public class PagosClienteLista : IEnumerable<verpagos_Result>
    {
        public List<verpagos_Result> Pagos { get; set; }
        = new List<verpagos_Result>();
        public int TotalRegistros => Pagos.Count;
        public IEnumerator<verpagos_Result> GetEnumerator()
        {
            return Pagos.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}