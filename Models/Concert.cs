using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConcertManagementApp.Models
{
    public class Concert
    {
        [Key]
        public int ConcertId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ConcertCode { get; set; } = string.Empty;

        [Required]
        public DateTime ConcertDate { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Planned";

        public decimal TicketPrice { get; set; }

        public int AvailableTickets { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public int BandId { get; set; }
        public int VenueId { get; set; }

        public virtual Band Band { get; set; } = null!;
        public virtual Venue Venue { get; set; } = null!;
        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public virtual ICollection<ConcertEquipment> ConcertEquipments { get; set; } = new List<ConcertEquipment>();
        public virtual ICollection<ConcertFlight> ConcertFlights { get; set; } = new List<ConcertFlight>();
        public virtual ICollection<Accommodation> Accommodations { get; set; } = new List<Accommodation>();
    }
}
