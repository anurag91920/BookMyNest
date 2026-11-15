
using System.ComponentModel.DataAnnotations;

namespace BookMyNest.Models
{
    public class Guest
    {
        [Key]
        public int GuestId { get; set; }

        [Required(ErrorMessage = "Guest name is required")]
        [StringLength(100)]
        public string GuestName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone]
        [StringLength(15)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }
    }
}
