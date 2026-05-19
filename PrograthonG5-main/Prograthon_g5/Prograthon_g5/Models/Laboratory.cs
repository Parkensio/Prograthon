using System.ComponentModel.DataAnnotations;

namespace Prograthon_g5.Models
{
    public class Laboratory
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Range(1, 500)]
        public int Capacity { get; set; }

        [Required]
        [StringLength(100)]
        public string Responsible { get; set; }
    }
}