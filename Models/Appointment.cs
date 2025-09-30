using CureHospital.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CureHospital.Models
{
    // Appointment Model
    // This model captures appointment details, linking patients and doctors,
    // along with scheduling and billing information.
    // It supports both existing patients (with PatientId) and new patients (with Patient
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }
        
        // 🔹 Patient Info
        public int PatientId { get; set; } // For old user
        [NotMapped]
        public string? PatientName { get; set; } // For new user

        public int? Age { get; set; } // For new user
        public string? Gender { get; set; } // For new user

        public int DoctorId { get; set; }
        public string Department { get; set; } = null!;

        // 🔹 Scheduling
        public DateTime ScheduleDate { get; set; } // From <input type="date" />
        public string Session { get; set; } = null!;   // Morning / Afternoon / Evening
        public TimeSpan ScheduleTime { get; set; }  // From <select> time options


        // 🔹 Billing
        [Column(TypeName = "decimal(10,2)")]
        public decimal ConsultationFee { get; set; }



        // 🔹 Navigation
        [ForeignKey("PatientId")]
        public virtual Patient? Patient { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; } = null!;

    }
}