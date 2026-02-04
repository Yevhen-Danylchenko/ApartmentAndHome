using System.ComponentModel.DataAnnotations;

namespace ApartmentAndHome.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Enter name")]
        [StringLength(35, ErrorMessage = "Name cannot be longer than 35 characters", MinimumLength =2)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Enter role")]
        public string Role { get; set; } // e.g., "Admin", "Agent", "Client"

        [Required(ErrorMessage = "Enter email")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }        

        [Required(ErrorMessage = "Enter password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm your password")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
