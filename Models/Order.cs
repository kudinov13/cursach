using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TablewareSalesApp.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Article { get; set; } = string.Empty;
        
        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;
        
        public DateTime? DeliveryDate { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "New";
        
        [MaxLength(200)]
        public string? DeliveryPoint { get; set; }
        
        public int? UserId { get; set; }

        // Navigation properties
        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }
        
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
