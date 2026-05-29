using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConcertManagementApp.Models
{
    public class Accommodation
    {
        [Key]
        public int AccommodationId { get; set; }

        public int NumberOfRooms { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int ConcertId { get; set; }
        public int HotelId { get; set; }

        public virtual Concert Concert { get; set; } = null!;
        public virtual Hotel Hotel { get; set; } = null!;
    }
}
