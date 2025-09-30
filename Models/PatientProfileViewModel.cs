using System;
using System.ComponentModel.DataAnnotations;

namespace CureHospital.Models
{
    public class PatientProfileViewModel
    {
        public int PatientId { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Contact { get; set; } = string.Empty;

        [Required]
        public string Gender { get; set; } = string.Empty;

        [MaxLength(100)]
        [Display(Name = "New Password")]
        public string? PasswordHash { get; set; }

        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }
    }
}
