using System.Collections;
using System.Collections.Generic;

namespace Motorlink.Proyectomecanica.Models
{
    public class ClientesLista : IEnumerable
    {
        public List<vercliente_Result> Clientes { get; set; }
        = new List<vercliente_Result>();
        public int TotalRegistros => Clientes.Count;
        public IEnumerator<vercliente_Result> GetEnumerator()
        {
            return Clientes.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}