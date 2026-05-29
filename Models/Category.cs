using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TablewareSalesApp.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? Description { get; set; }

        // Navigation property
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
