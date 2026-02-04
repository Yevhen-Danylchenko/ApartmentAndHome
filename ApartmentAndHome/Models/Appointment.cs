using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmentAndHome.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "DateTime is required")]
        [DataType(DataType.DateTime)]
        public DateTime DateTime { get; set; }

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; } // e.g., "123 Main St, Apt 4B"

        //[Required(ErrorMessage = "ClientId is required")]
        public int? ClientId { get; set; } // Reference to Client

        //[Required(ErrorMessage = "PropertyId is required")]
        public int? PropertyId { get; set; } // Reference to Property

        public Client? Client { get; set; }
        public Property? Property { get; set; }
    }
}
