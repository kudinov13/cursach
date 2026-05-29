using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConcertManagementApp.Models
{
    public class Ticket
    {
        [Key]
        public int TicketId { get; set; }

        [Required]
        [MaxLength(50)]
        public string TicketNumber { get; set; } = string.Empty;

        public DateTime PurchaseDate { get; set; }

        public decimal Price { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active";

        [MaxLength(200)]
        public string? CustomerName { get; set; }

        [MaxLength(20)]
        public string? CustomerPhone { get; set; }

        [MaxLength(200)]
        public string? CustomerEmail { get; set; }

        public int ConcertId { get; set; }
        public int? UserId { get; set; }

        public virtual Concert Concert { get; set; } = null!;
        public virtual User? User { get; set; }
    }
}
