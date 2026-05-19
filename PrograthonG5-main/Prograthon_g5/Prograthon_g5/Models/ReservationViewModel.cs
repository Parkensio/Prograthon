using System;

namespace Prograthon_g5.Models
{
    public class ReservationViewModel
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string LabName { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string Estado { get; set; }
    }
}
