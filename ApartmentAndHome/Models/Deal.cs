using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ApartmentAndHome.Models
{
    public class Deal
    {
        public int Id { get; set; }

        //[Required(ErrorMessage = "PropertyId is required")]
        public int? PropertyId { get; set; } // Reference to Property

        //[Required(ErrorMessage = "ClientId is required")]
        public int? ClientId { get; set; } // Reference to Client

        [Required(ErrorMessage = "Deal date is required")]
        public string Status { get; set; } // e.g., "Pending", "Completed", "Cancelled"

        [Required(ErrorMessage = "Deal amount is required")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public Client? Client { get; set; }

        public Property? Property { get; set; }

    }
}
