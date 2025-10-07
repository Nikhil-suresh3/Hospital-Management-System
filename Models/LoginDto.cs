using System.ComponentModel.DataAnnotations;

namespace CureHospital.Models
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }
    }

    public class TokenResponse
    {
        public string Token { get; set; }
        
    }
}
