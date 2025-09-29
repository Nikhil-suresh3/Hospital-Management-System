using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Required]
        public int UserId { get; set; }

        

        

        public string Specialization { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        [InverseProperty("Doctor")]
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        [InverseProperty("Doctor")]
        public ICollection<LabReport> LabReports { get; set; } = new List<LabReport>();

    }

}