namespace CureHospital.Models
{
    public class DoctorLabReportsViewModel
    {
        public Doctor Doctor { get; set; } = null!;
        public List<LabReport> Reports { get; set; } = null!;
        public string SearchName { get; set; }=String.Empty;
        public string TestType { get; set; } = String.Empty;
    }

}
