using CureHospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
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

        //public IActionResult Dashboard()
        //{
        //    var model = new LabDashboardViewModel
        //    {
        //        TotalReports = _context.LabReports.Count(),
        //        ReportsToday = _context.LabReports.Count(r => r.UploadedOn.Date == DateTime.Today),
        //        ReportTypes = _context.LabReports
        //            .GroupBy(r => r.TestType)
        //            .Select(g => new { Type = g.Key, Count = g.Count() })
        //            .ToList()
        //    };

        //    return View("~/Views/LabReport/Dashboard.cshtml", model);
        //}
        //public IActionResult Dashboard()
        //{
        //    var model = new LabDashboardViewModel
        //    {
        //        TotalReports = _context.LabReports.Count(),
        //        ReportsToday = _context.LabReports.Count(r => r.UploadedOn.Date == DateTime.Today),
        //        ReportTypes = _context.LabReports
        //            .GroupBy(r => r.TestType)
        //            .Select(g => new ReportTypeSummary
        //            {
        //                Type = g.Key,
        //                Count = g.Count()
        //            })
        //            .ToList()
        //    };

        //    return View("~/Views/LabReport/Dashboard.cshtml", model);
        //}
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

            ViewBag.Patients = _context.Patients.Include(p => p.User).ToList();
            ViewBag.Doctors = _context.Doctors.Include(d => d.User).ToList();
            ViewBag.TestTypes = new List<string> { "Blood Test", "X-Ray", "MRI", "CT Scan", "ECG", "Urine Test" };

            return View("~/Views/LabReport/Dashboard.cshtml", model);
        }



        //[HttpGet]
        //public IActionResult Upload()
        //{
        //    ViewBag.Patients = _context.Patients
        //        .Include(p => p.User)
        //        .Where(p => p.User.Role == "Patient")
        //        .ToList();

        //    ViewBag.Doctors = _context.Doctors
        //        .Include(d => d.User)
        //        .Where(d => d.User.Role == "Doctor")
        //        .ToList();

        //    return View("~/Views/LabReport/Upload.cshtml");
        //}
        [HttpGet]
        //public IActionResult Upload()
        //{
        //    var patients = _context.Patients
        //        .Include(p => p.User)
        //        .Where(p => p.User.Role == "Patient")
        //        .ToList();

        //    ViewBag.Patients = patients;

        //    var doctors = _context.Doctors
        //        .Include(d => d.User)
        //        .Where(d => d.User.Role == "Doctor")
        //        .ToList();

        //    ViewBag.Doctors = doctors;

        //    return View("~/Views/LabReport/Upload.cshtml");
        //}
        [HttpGet]
        public IActionResult Upload()
        {
            var patients = _context.Patients
                .Include(p => p.User)
                .Where(p => p.User.Role == "Patient")
                .ToList();

            ViewBag.Patients = patients;

            var doctors = _context.Doctors
                .Include(d => d.User)
                .Where(d => d.User.Role == "Doctor")
                .ToList();

            ViewBag.Doctors = doctors;

            ViewBag.TestTypes = new List<string>
    {
        "Blood Test", "X-Ray", "MRI", "CT Scan", "ECG", "Urine Test"
    };

            return View("~/Views/LabReport/Upload.cshtml");
        }


        //[HttpPost]
        //public async Task<IActionResult> Upload(LabReport report, IFormFile file)
        //{
        //    if (!ModelState.IsValid || file == null)
        //        return View("~/Views/LabReport/Upload.cshtml", report);

        //    var fileName = Path.GetFileName(file.FileName);
        //    var path = Path.Combine(_env.WebRootPath, "labreports", fileName);

        //    using (var stream = new FileStream(path, FileMode.Create))
        //    {
        //        await file.CopyToAsync(stream);
        //    }

        //    report.ReportFile = "/labreports/" + fileName;
        //    report.UploadedOn = DateTime.Now;

        //    _context.LabReports.Add(report);

        //    var patientName = _context.Patients
        //        .Include(p => p.User)
        //        .First(p => p.PatientId == report.PatientId)
        //        .User.Name;

        //    var bill = new BillingSection
        //    {
        //        PatientId = report.PatientId,
        //        PatientName = patientName,
        //        BillType = BillType.Lab.ToString(),
        //        PaymentMethod = "Cash",
        //        PayStatus = PayStatus.Paid.ToString(),
        //        Amount = 500,
        //        BillDate = DateTime.Now
        //    };

        //    _context.BillingSections.Add(bill);
        //    await _context.SaveChangesAsync();

        //    return RedirectToAction("Dashboard");
        //}
        [HttpPost]
        public async Task<IActionResult> Upload(LabReport report, IFormFile file, string paymentMethod)
        {
            if (!ModelState.IsValid || file == null)
                return RedirectToAction("Dashboard");

            var fileName = Path.GetFileName(file.FileName);
            var path = Path.Combine(_env.WebRootPath, "labreports", fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            //i need to update this line

            //report.ReportFile = "/labreports/" + fileName;
            report.UploadedOn = DateTime.Now;

            _context.LabReports.Add(report);

            decimal amount = report.TestType switch
            {
                "Blood Test" => 500,
                "X-Ray" => 800,
                "MRI" => 2000,
                "CT Scan" => 1500,
                "ECG" => 600,
                "Urine Test" => 300,
                _ => 400
            };

            var patientName = _context.Patients.Include(p => p.User)
                .First(p => p.PatientId == report.PatientId).User.Name;

            var bill = new BillingSection
            {
                PatientId = report.PatientId,
                //PatientName = Appointment.patientName,
                BillType = BillType.Lab.ToString(),
                PaymentMethod = paymentMethod,
                PayStatus = PayStatus.Paid.ToString(),
                Amount = amount,
                BillDate = DateTime.Now
            };

            _context.BillingSections.Add(bill);
            await _context.SaveChangesAsync();

            return RedirectToAction("Dashboard");
        }

        public IActionResult History()
        {
            var history = _context.LabReports
                .Include(r => r.Patient)
                .ThenInclude(p => p.User)
                .OrderByDescending(r => r.UploadedOn)
                .Select(r => new LabReportHistoryViewModel
                {
                    PatientName = r.Patient.User.Name,
                    TestType = r.TestType,
                    UploadedOn = r.UploadedOn
                })
                .ToList();

            return View("~/Views/LabReport/History.cshtml", history);
        }
        //[HttpGet]
        //public IActionResult LabProfile()
        //{
        //    var userId = HttpContext.Session.GetInt32("UserId"); // or however you're tracking login
        //    if (userId == null)
        //        return RedirectToAction("LandingPage", "Hospital");

        //    var technician = _context.Users.FirstOrDefault(u => u.UserId == userId);
        //    if (technician == null)
        //        return NotFound();

        //    return View("~/Views/LabReport/Profile.cshtml", technician);
        //}
        //public IActionResult Profile()
        //{
        //    var userId = HttpContext.Session.GetInt32("UserId");
        //    if (userId == null)
        //        return RedirectToAction("LandingPage", "Hospital");

        //    var technician = _context.Users.FirstOrDefault(u => u.UserId == userId);
        //    if (technician == null)
        //        return NotFound();

        //    return View("~/Views/LabReport/Profile.cshtml", technician);
        //}


        //[HttpPost]
        //public async Task<IActionResult> LabProfile(User updatedUser)
        //{
        //    var user = await _context.Users.FindAsync(updatedUser.UserId);
        //    if (user == null)
        //        return NotFound();

        //    user.Name = updatedUser.Name;
        //    user.Email = updatedUser.Email;
        //    user.Phone = updatedUser.Phone;
        //    user.Address = updatedUser.Address;

        //    await _context.SaveChangesAsync();
        //    ViewBag.Message = "Profile updated successfully!";
        //    return View("~/Views/LabReport/Profile.cshtml", user);
        //}
        //[HttpPost]
        //public async Task<IActionResult> LabProfile(User updatedUser)
        //{
        //    var user = await _context.Users.FindAsync(updatedUser.UserId);
        //    if (user == null)
        //        return NotFound();

        //    user.Name = updatedUser.Name;
        //    user.Email = updatedUser.Email;
        //    user.Contact = updatedUser.Contact;
        //    user.Gender = updatedUser.Gender;

        //    await _context.SaveChangesAsync();
        //    ViewBag.Message = "Profile updated successfully!";
        //    return View("~/Views/LabReport/Profile.cshtml", user);
        //}



    }
}

