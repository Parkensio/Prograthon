using System.ComponentModel.DataAnnotations;

namespace Prograthon_g5.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int LaboratoryId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan HoraFin { get; set; }

        public string Estado { get; set; } = "activa";

        // Navigation properties (optional for in-memory use)
        public User User { get; set; }
        public Laboratory Laboratory { get; set; }
    }
}
