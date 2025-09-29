using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models

{

    public class Patient

    {

        [Key]

        public int PatientId { get; set; }

        [Required]

        [DataType(DataType.Date)]

        [Display(Name = "Date of Birth")]

        public DateTime DateOfBirth { get; set; }

        

       

      

        [MaxLength(500)]

        public string Address { get; set; } = string.Empty;

        [Required]

        [MaxLength(255)]

        [Display(Name = "Password")]

        public string Password { get; set; } = string.Empty;
        [Required]

        public int UserId { get; set; }

        [ForeignKey("UserId")]

        public virtual User User { get; set; } =null!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<LabReport> LabReports { get; set; } = new List<LabReport>();

        public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();

        public ICollection<BillingSection> Bills { get; set; } = new List<BillingSection>();

    }

}

