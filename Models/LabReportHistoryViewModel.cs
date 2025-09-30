namespace CureHospital.Models
{
    public class LabReportHistoryViewModel
    {
        public int ReportId { get; set; } // ✅ used for download/view actions
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string TestType { get; set; } = string.Empty;
        public DateTime UploadedOn { get; set; }
        public string? FileName { get; set; }

    }
}
