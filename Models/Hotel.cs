using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ConcertManagementApp.Models
{
    public class Hotel
    {
        [Key]
        public int HotelId { get; set; }

        [Required]
        [MaxLength(200)]
        public string HotelName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Rating { get; set; }

        public decimal PricePerNight { get; set; }

        public int AvailableRooms { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(20)]
        public string? ContactPhone { get; set; }

        public string? PhotoPath { get; set; }

        public virtual ICollection<Accommodation> Accommodations { get; set; } = new List<Accommodation>();
    }
}
