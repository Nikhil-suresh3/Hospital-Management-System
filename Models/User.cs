using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class User
    {
        [Key]
       
        [Required(ErrorMessage = "Name is required")]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Gender { get; set; } = string.Empty;


        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        public string PasswordHash { get; set; } = string.Empty;
        [Required(ErrorMessage = "Contact is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string Contact { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        [Display(Name = "User Role")]
        [EnumDataType(typeof(UserRole))]
        public string Role { get; set; } = string.Empty;// Default role
    }
    public enum UserRole
    {
        Admin,
        Doctor,
        Pharmacist,
        Labtechnician,
        Receptionist,
        Patient
    }


}