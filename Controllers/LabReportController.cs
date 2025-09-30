using CureHospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CureHospital.Controllers
{
    public class LabReportController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly IWebHostEnvironment _env;

        public LabReportController(HospitalDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 📊 Dashboard View
        public IActionResult Dashboard()
        {
            var model = new LabDashboardViewModel
            {
                TotalReports = _context.LabReports.Count(),
                ReportsToday = _context.LabReports.Count(r => r.UploadedOn.Date == DateTime.Today),
                ReportTypes = _context.LabReports
                    .GroupBy(r => r.TestType)
                    .Select(g => new ReportTypeSummary
                    {
                        Type = g.Key,
                        Count = g.Count()
                    })
                    .ToList()
            };

            ViewBag.Doctors = _context.Doctors.Include(d => d.User).ToList();
            ViewBag.Patients = _context.Patients.Include(p => p.User).ToList();
            ViewBag.TestTypes = new List<string>
            {
                "Blood Test", "X-Ray", "MRI", "CT Scan", "ECG", "Urine Test",
                "Liver Function Test", "Thyroid Test", "COVID-19 Test"
            };

            return View("~/Views/LabReport/Dashboard.cshtml", model);
        }

        // 📥 Upload Form
        [HttpGet]
        public IActionResult Upload()
        {
            ViewBag.Doctors = _context.Doctors.Include(d => d.User).ToList();
            ViewBag.Patients = _context.Patients.Include(p => p.User).ToList();
            ViewBag.TestTypes = new List<string>
            {
                "Blood Test", "X-Ray", "MRI", "CT Scan", "ECG", "Urine Test",
                "Liver Function Test", "Thyroid Test", "COVID-19 Test"
            };

            return View("~/Views/LabReport/Upload.cshtml");
        }

        // 📤 Upload Handler (with patient search)
        [HttpPost]
        //public async Task<IActionResult> Upload(int patientId, int doctorId, string testType, IFormFile file, string paymentMethod)
        //{
        //    if (patientId == 0 || doctorId == 0 || string.IsNullOrWhiteSpace(testType) || file == null)
        //    {
        //        TempData["Error"] = "Missing required fields.";
        //        return RedirectToAction("Dashboard");
        //    }

        //    var patient = _context.Patients.Include(p => p.User).FirstOrDefault(p => p.PatientId == patientId);
        //    var doctor = _context.Doctors.Include(d => d.User).FirstOrDefault(d => d.DoctorId == doctorId);

        //    if (patient == null || doctor == null)
        //    {
        //        TempData["Error"] = "Invalid patient or doctor selection.";
        //        return RedirectToAction("Dashboard");
        //    }

        //    using var memoryStream = new MemoryStream();
        //    await file.CopyToAsync(memoryStream);
        //    var fileBytes = memoryStream.ToArray();
        //    var fileName = Path.GetFileName(file.FileName);

        //    var report = new LabReport
        //    {
        //        PatientId = patient.PatientId,
        //        DoctorId = doctor.DoctorId,
        //        TestType = testType,
        //        ReportFileData = fileBytes,
        //        FileName = fileName,
        //        UploadedOn = DateTime.Now
        //    };

        //    _context.LabReports.Add(report);

        //    decimal amount = testType switch
        //    {
        //        "Blood Test" => 500,
        //        "X-Ray" => 800,
        //        "MRI" => 2000,
        //        "CT Scan" => 1500,
        //        "ECG" => 600,
        //        "Urine Test" => 300,
        //        "Liver Function Test" => 700,
        //        "Thyroid Test" => 650,
        //        "COVID-19 Test" => 900,
        //        _ => 400
        //    };

        //    var bill = new BillingSection
        //    {
        //        PatientId = patient.PatientId,
        //        PatientName = patient.User.Name,
        //        BillType = BillType.Lab.ToString(),
        //        PaymentMethod = paymentMethod,
        //        PayStatus = PayStatus.Paid.ToString(),
        //        Amount = amount,
        //        BillDate = DateTime.Now
        //    };

        //    _context.BillingSections.Add(bill);
        //    await _context.SaveChangesAsync();

        //    TempData["Success"] = "Lab report uploaded and billed successfully.";
        //    return RedirectToAction("Dashboard");
        //}
        [HttpPost]
        public async Task<IActionResult> Upload(int patientId, int doctorId, string testType, IFormFile file, string paymentMethod)
        {
            if (patientId == 0 || doctorId == 0 || string.IsNullOrWhiteSpace(testType) || file == null)
                return Json(new { success = false, message = "Missing required fields." });

            var patient = _context.Patients.Include(p => p.User).FirstOrDefault(p => p.PatientId == patientId);
            var doctor = _context.Doctors.Include(d => d.User).FirstOrDefault(d => d.DoctorId == doctorId);

            if (patient == null || doctor == null)
                return Json(new { success = false, message = "Invalid patient or doctor selection." });

            try
            {
                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                var fileBytes = memoryStream.ToArray();
                var fileName = Path.GetFileName(file.FileName);

                var report = new LabReport
                {
                    PatientId = patient.PatientId,
                    DoctorId = doctor.DoctorId,
                    TestType = testType,
                    ReportFileData = fileBytes,
                    FileName = fileName,
                    UploadedOn = DateTime.Now
                };

                _context.LabReports.Add(report);

                decimal amount = testType switch
                {
                    "Blood Test" => 500,
                    "X-Ray" => 800,
                    "MRI" => 2000,
                    "CT Scan" => 1500,
                    "ECG" => 600,
                    "Urine Test" => 300,
                    "Liver Function Test" => 700,
                    "Thyroid Test" => 650,
                    "COVID-19 Test" => 900,
                    _ => 400
                };

                var bill = new BillingSection
                {
                    PatientId = patient.PatientId,
                    PatientName = patient.User.Name,
                    BillType = BillType.Lab.ToString(),
                    PaymentMethod = paymentMethod,
                    PayStatus = PayStatus.Paid.ToString(),
                    Amount = amount,
                    BillDate = DateTime.Now
                };

                _context.BillingSections.Add(bill);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "✅ Lab report uploaded and billed successfully." });
            }
            catch (Exception ex)
            {
                // Optional: log ex.Message
                return Json(new { success = false, message = "❌ Upload failed. Please try again." });
            }
        }


        // 📜 History View
        public IActionResult History()
        {
            var history = _context.LabReports
                .Include(r => r.Patient).ThenInclude(p => p.User)
                .Include(r => r.Doctor).ThenInclude(d => d.User)
                .OrderByDescending(r => r.UploadedOn)
                .Select(r => new LabReportHistoryViewModel
                {
                    ReportId = r.ReportId,
                    PatientName = r.Patient.User.Name,
                    DoctorName = r.Doctor.User.Name,
                    TestType = r.TestType,
                    UploadedOn = r.UploadedOn,
                    FileName = r.FileName
                })
                .ToList();

            return View("~/Views/LabReport/History.cshtml", history);
        }

        // 📥 Download PDF
        public IActionResult Download(int id)
        {
            var report = _context.LabReports.FirstOrDefault(r => r.ReportId == id);
            if (report == null || report.ReportFileData == null)
                return NotFound();

            return File(report.ReportFileData, "application/pdf", report.FileName ?? "LabReport.pdf");
        }
        [HttpPost]
        public IActionResult Logout()
        {
            TempData.Clear(); // Clears success/error messages
                              // Optionally clear session or authentication here
            return RedirectToAction("LandingPage","Hospital");
        }
    }
}
