using System.ComponentModel.DataAnnotations;

namespace CureHospital.Models
{
    public class PatientRegistrationViewModel
    {
        

            [Required]
            [Display(Name = "Full Name")]
            public string FullName { get; set; }

            [Required]
            [DataType(DataType.Date)]
            [Display(Name = "Date of Birth")]
            public DateTime DateOfBirth { get; set; }

            [Required]
            public string Gender { get; set; }

            [Required]
            [RegularExpression(@"^\d{10}$", ErrorMessage = "Contact must be 10 digits.")]
            public string Contact { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            public string Address { get; set; }

            [Required]
            [DataType(DataType.Password)]
            [MinLength(6)]
            [Display(Name = "Password")]
            public string Password { get; set; }
        }
    }

