using CureHospital.Models;
using Microsoft.AspNetCore.Mvc;

public interface ILabReportService
{
    List<LabReport> GetReportsForDoctor(int doctorId, string? searchName, string? testType);
    List<object> FetchReports(string query, string doctorEmail);
    FileResult ViewReport(int reportId);
}
