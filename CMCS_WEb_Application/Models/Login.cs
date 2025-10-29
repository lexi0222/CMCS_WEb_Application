using System.ComponentModel.DataAnnotations;

namespace CMCS_WEb_Application.Models
{
    public class Login
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // Admin or Lecturer
    }
}
