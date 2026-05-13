using System;

namespace Motorlink.Proyectomecanica.Models
{
    public class CrearHorarioTrabajoVM
    {
        public int IdTrabajador { get; set; }

        public string DiaSemana { get; set; }

        public TimeSpan HoraInicio { get; set; }

        public TimeSpan HoraFin { get; set; }

        public bool Disponible { get; set; } = true;

    }
}