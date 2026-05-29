using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConcertManagementApp.Models
{
    public class ConcertEquipment
    {
        [Key]
        public int ConcertEquipmentId { get; set; }

        public int Quantity { get; set; }

        public int ConcertId { get; set; }
        public int EquipmentId { get; set; }

        public virtual Concert Concert { get; set; } = null!;
        public virtual Equipment Equipment { get; set; } = null!;
    }
}
