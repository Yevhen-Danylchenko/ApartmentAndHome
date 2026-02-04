//using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ApartmentAndHome.Models
{
    public class User
    {        
        public int Id { get; set; }

        [Required]
        [StringLength(35, ErrorMessage = "Name must be at least 2 characters long.", MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        public string Role { get; set; } // e.g., "Admin", "Agent", "Client"

        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
