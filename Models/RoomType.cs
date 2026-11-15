
using System.ComponentModel.DataAnnotations;

namespace BookMyNest.Models
{
    public class RoomType
    {
        [Key]
        public int RoomTypeId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        [Required]
        public decimal PricePerNight { get; set; }

        [Required]
        public int Capacity { get; set; }
    }
}
