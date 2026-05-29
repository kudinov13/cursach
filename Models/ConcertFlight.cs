using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConcertManagementApp.Models
{
    public class ConcertFlight
    {
        [Key]
        public int ConcertFlightId { get; set; }

        public int NumberOfSeats { get; set; }

        public int ConcertId { get; set; }
        public int FlightId { get; set; }

        public virtual Concert Concert { get; set; } = null!;
        public virtual Flight Flight { get; set; } = null!;
    }
}
