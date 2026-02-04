using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmentAndHome.Models
{
    public class Property
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Type is required")]
        public string Type { get; set; } // e.g., "Apartment", "House"

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; } // e.g., "Available", "Sold", "Rented"

        [Required(ErrorMessage = "Price is required")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        //[Required(ErrorMessage = "UserId is required")]
        public string? UserId { get; set; } 

        [Required(ErrorMessage = "Photos are required")]
        public List<string> Photos { get; set; }
        public User? User { get; set; }
    }
}
