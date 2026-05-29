using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ConcertManagementApp.Models
{
    public class Flight
    {
        [Key]
        public int FlightId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FlightNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string DepartureCity { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ArrivalCity { get; set; } = string.Empty;

        public DateTime DepartureTime { get; set; }

        public DateTime ArrivalTime { get; set; }

        [MaxLength(200)]
        public string? Airline { get; set; }

        public decimal Price { get; set; }

        public int AvailableSeats { get; set; }

        public virtual ICollection<ConcertFlight> ConcertFlights { get; set; } = new List<ConcertFlight>();
    }
}
