using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ConcertManagementApp.Models
{
    public class Venue
    {
        [Key]
        public int VenueId { get; set; }

        [Required]
        [MaxLength(200)]
        public string VenueName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        public int Capacity { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(20)]
        public string? ContactPhone { get; set; }

        public string? PhotoPath { get; set; }

        public virtual ICollection<Concert> Concerts { get; set; } = new List<Concert>();
    }
}
