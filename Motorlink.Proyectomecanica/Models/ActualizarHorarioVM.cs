using System;

namespace Motorlink.Proyectomecanica.Models
{
    public class ActualizarHorarioVM
    {
        public int Id { get; set; }

        public string DiaSemana { get; set; }

        public TimeSpan HoraInicio { get; set; }

        public TimeSpan HoraFin { get; set; }
    }
}