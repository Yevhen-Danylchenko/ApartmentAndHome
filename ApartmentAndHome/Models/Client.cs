using System.ComponentModel.DataAnnotations;

namespace ApartmentAndHome.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(35, ErrorMessage = "Name must be at least 2 characters long.", MinimumLength = 2)]
        public string Name { get; set; }

        [Required(ErrorMessage = "ContactInfo is required")]
        public string ContactInfo { get; set; }

        [Required(ErrorMessage = "History is required")]
        [StringLength(500, ErrorMessage = "History cannot exceed 500 characters.", MinimumLength = 10)]
        public string History { get; set; } // e.g., "Purchased 2 properties", "Rented 1 apartment"
    }
}
