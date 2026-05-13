using System.Collections;
using System.Collections.Generic;

namespace Motorlink.Proyectomecanica.Models
{
    public class HorariosLista : IEnumerable
    {
        public List<todosloshorarios_Result> Horario { get; set; }
        = new List<todosloshorarios_Result>();
        public int TotalRegistros => Horario.Count;
        public IEnumerator<todosloshorarios_Result> GetEnumerator()
        {
            return Horario.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}