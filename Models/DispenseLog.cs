namespace HospitalManagementSystem.Models
{
    public class DispenseLog
    {
        public int DispenseLogId { get; set; }
        public string? MedicineName { get; set; }
        public string? PharmacistName { get; set; }
        public DateTime DispensedOn { get; set; }
    }

}


