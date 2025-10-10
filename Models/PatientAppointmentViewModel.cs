namespace CureHospital.Models
{
    public class PatientAppointmentViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public List<AppointmentInfo> Appointments { get; set; }
    }

    public class AppointmentInfo
    {
        public DateTime Time { get; set; }
        public string Department { get; set; }
        public string DoctorName { get; set; }
    }
}
