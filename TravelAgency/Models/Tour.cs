using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace TravelAgency.Models
{
    public class Tour
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string? Title { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public int DirectionId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(500)]
        public string? Route {  get; set; }
        
        public int Duration { get; set; }

        [Required]
        public double? Price { get; set; }

        public string? ImageUrl { get; set; }
    }
}
