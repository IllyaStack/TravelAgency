using System.ComponentModel.DataAnnotations;

namespace TravelAgency.Models
{
    public class Direction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string? Name { get; set; }
    }
}