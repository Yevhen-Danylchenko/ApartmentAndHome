using System.ComponentModel.DataAnnotations;

namespace ApartmentAndHome.Models
{
    public class Report
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Report title is required")]
        public string Type { get; set; } // e.g., "Sales", "Rentals"

        [Required(ErrorMessage = "Generated date is required")]
        [DataType(DataType.DateTime)]
        public DateTime GeneratedDate { get; set; } // When the report was generated

        [Required(ErrorMessage = "Report data is required")]
        public  string Data { get; set; } // JSON or XML formatted data

        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}
