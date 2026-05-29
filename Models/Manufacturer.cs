using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TablewareSalesApp.Models
{
    public class Manufacturer
    {
        [Key]
        public int ManufacturerId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string ManufacturerName { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string? Country { get; set; }
        
        [MaxLength(200)]
        public string? ContactInfo { get; set; }

        // Navigation property
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
