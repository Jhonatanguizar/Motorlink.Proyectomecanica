using System.Collections;
using System.Collections.Generic;

namespace Motorlink.Proyectomecanica.Models
{
    public class VerserviciosLista : IEnumerable<verservicios>
    {
        public List<verservicios> Servicios { get; set; }
        = new List<verservicios>();
        public int TotalRegistros => Servicios.Count;
        public IEnumerator<verservicios> GetEnumerator()
        {
            return Servicios.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}