using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ConcertManagementApp.Models
{
    public class Band
    {
        [Key]
        public int BandId { get; set; }

        [Required]
        [MaxLength(200)]
        public string BandName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Genre { get; set; }

        [MaxLength(50)]
        public string? ContactPerson { get; set; }

        [MaxLength(20)]
        public string? ContactPhone { get; set; }

        [MaxLength(200)]
        public string? Email { get; set; }

        public string? PhotoPath { get; set; }

        public virtual ICollection<Concert> Concerts { get; set; } = new List<Concert>();
    }
}
