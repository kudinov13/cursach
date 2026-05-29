using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TablewareSalesApp.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string? Description { get; set; }
        
        [Required]
        public int CategoryId { get; set; }
        
        [Required]
        public int ManufacturerId { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string Unit { get; set; } = "шт";
        
        [Required]
        public int StockQuantity { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Discount { get; set; }
        
        [MaxLength(500)]
        public string? ImagePath { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }
        
        [ForeignKey(nameof(ManufacturerId))]
        public virtual Manufacturer? Manufacturer { get; set; }
        
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Computed property for final price
        public decimal FinalPrice => Price * (1 - Discount / 100);

        public bool HasDiscount => Discount > 0;
        
        public bool IsOutOfStock => StockQuantity == 0;
    }
}
