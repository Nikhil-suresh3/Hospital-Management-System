using System.ComponentModel.DataAnnotations;

namespace CureHospital.Models
{
    public class LabDashboardViewModel
    {
        [Display(Name = "Total Lab Reports")]
        public int TotalReports { get; set; }

        [Display(Name = "Reports Uploaded Today")]
        public int ReportsToday { get; set; }

        [Display(Name = "Report Type Breakdown")]
        public List<ReportTypeSummary> ReportTypes { get; set; } = new();
    }

    public class ReportTypeSummary
    {
        public string Type { get; set; } = string.Empty;
        public int Count { get; set; }
    }

}
