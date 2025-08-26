using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wits_ehub.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; }= string.Empty;

        [Required(ErrorMessage = "Cell number is required")]
        [Phone(ErrorMessage = "Enter a valid phone number")]
        public string CellNumber { get; set; }=string.Empty;

        public string? StudentNumber { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [NotMapped]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
        public string? BusinessName { get; set; }

        public bool IsBusinessRegistered { get; set; }

        public string? BusinessSector { get; set; } // e.g., Technology, Retail, Agriculture

        public string Role { get; set; } = "Student";
        public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
        public string? PasswordResetToken { get; set; }
        public DateTime? TokenExpiry { get; set; }
    }
}
