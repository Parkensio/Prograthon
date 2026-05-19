using System.ComponentModel.DataAnnotations;

namespace Prograthon_g5.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Type { get; set; } // Estudiante o Profesor
    }
}