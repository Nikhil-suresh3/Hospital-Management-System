namespace CureHospital.Models
{
    public class LabReportHistoryViewModel
    {
        public string PatientName { get; set; } = string.Empty;
        public string TestType { get; set; } = string.Empty;
        public string ReportFile { get; set; } = string.Empty;
        public DateTime UploadedOn { get; set; }
    }
}
