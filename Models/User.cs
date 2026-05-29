using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TablewareSalesApp.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Login { get; set; } = string.Empty;
        
        [Required]
        public string Password { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string? MiddleName { get; set; }
        
        [Required]
        public string Role { get; set; } = "Guest";

        // Navigation property
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }
}
