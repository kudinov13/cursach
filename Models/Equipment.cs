using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ConcertManagementApp.Models
{
    public class Equipment
    {
        [Key]
        public int EquipmentId { get; set; }

        [Required]
        [MaxLength(200)]
        public string EquipmentName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        public decimal DailyRate { get; set; }

        public int AvailableQuantity { get; set; }

        public string? PhotoPath { get; set; }

        public virtual ICollection<ConcertEquipment> ConcertEquipments { get; set; } = new List<ConcertEquipment>();
    }
}
