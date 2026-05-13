using System.Collections;
using System.Collections.Generic;

namespace Motorlink.Proyectomecanica.Models
{
    public class HorarioTLista : IEnumerable<verhorariotrabajador_Result>
    {
        public List<verhorariotrabajador_Result> HorarioT { get; set; }
        = new List<verhorariotrabajador_Result>();
        public int TotalRegistros => HorarioT.Count;
        public IEnumerator<verhorariotrabajador_Result> GetEnumerator()
        {
            return HorarioT.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}