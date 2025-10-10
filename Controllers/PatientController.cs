using System.Linq;
using CureHospital.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CureHospital.Controllers
{
    public class PatientController : Controller
    {
        private readonly HospitalDbContext _context;

        public PatientController(HospitalDbContext context)
        {
            _context = context;
        }

        // GET: Patient/Registration
        [HttpGet]
        public IActionResult PatientRegistration()
        {
            ViewBag.HideHeader = true;
            ViewBag.HideFooter = true;
            return View(new PatientRegistrationViewModel());
        }

        // POST: Patient/Registration
        [HttpPost]
        [ValidateAntiForgeryToken]
    public IActionResult Register(PatientRegistrationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Please correct the errors and try again.";
            return View("PatientRegistration", model);
        }

        if (_context.Users.Any(u => u.Email == model.Email))
        {
            ModelState.AddModelError("Email", "Email is already registered.");
            TempData["ErrorMessage"] = "Please correct the errors and try again.";
            return View("PatientRegistration", model);
        }

        var passwordHasher = new PasswordHasher<User>();
        var user = new User
        {
            Name = model.FullName,
            Email = model.Email,
            Gender = model.Gender,
            Contact = model.Contact,
            Role = UserRole.Patient.ToString()
        };

        string hashedPassword = passwordHasher.HashPassword(user, model.Password);
        user.PasswordHash = hashedPassword;

        _context.Users.Add(user);
        _context.SaveChanges();

        var patient = new Patient
        {
            UserId = user.UserId,
            Password = hashedPassword, //  Store hashed password here too
            Address = model.Address,
            DateOfBirth = model.DateOfBirth
        };

        _context.Patients.Add(patient);
        _context.SaveChanges();

        TempData["SuccessMessage"] = "Registration successful!";
        return RedirectToAction("LandingPage", "Hospital");
    }


    // GET: Patient/Login
    [HttpGet]
        public IActionResult PatientLogin()
        {
            ViewBag.HideHeader = true;
            ViewBag.HideFooter = true;
            return View();
        }

        // POST: Patient/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PatientLogin(string email, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Email == email && u.Role == UserRole.Patient.ToString());

            if (user != null)
            {
                var hasher = new PasswordHasher<User>();
                var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);

                if (result == PasswordVerificationResult.Success)
                {
                    HttpContext.Session.SetString("PatientEmail", email);
                    TempData["SuccessMessage"] = "Login successful!";
                    return RedirectToAction("PatientDashboard");
                }
            }

            ViewBag.ErrorMessage = "Invalid email or password.";
            return View();
        }

        // GET: Patient/Dashboard
        [HttpGet]
        public IActionResult PatientDashboard()
        {
            var email = HttpContext.Session.GetString("PatientEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("PatientLogin");

            var patient = _context.Patients
                .Include(p => p.User)
                .Include(p => p.Appointments).ThenInclude(a => a.Doctor).ThenInclude(d => d.User)
                .Include(p => p.LabReports)
                .Include(p => p.Medicines)
                .Include(p => p.Bills)
                .FirstOrDefault(p => p.User.Email == email);

            if (patient == null)
                return RedirectToAction("PatientLogin");

            return View(patient);
        }

        [HttpGet]
        public IActionResult LatestAppointment()
        {
            var email = HttpContext.Session.GetString("PatientEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("PatientLogin");

            var patient = _context.Patients
                .Include(p => p.Appointments).ThenInclude(a => a.Doctor).ThenInclude(d => d.User)
                .FirstOrDefault(p => p.User.Email == email);

            if (patient == null)
                return RedirectToAction("PatientLogin");

            var latestAppointment = patient.Appointments
                .OrderByDescending(a => a.ScheduleDate)
                .FirstOrDefault();

            return View(latestAppointment);
        }

        [HttpGet]
        public IActionResult LabReports()
        {
            var email = HttpContext.Session.GetString("PatientEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("PatientLogin");

            var patient = _context.Patients
                .Include(p => p.LabReports)
                .FirstOrDefault(p => p.User.Email == email);

            return View(patient);
        }
        [HttpGet]
        public IActionResult DownloadReport(int reportId)
        {
            var report = _context.LabReports.FirstOrDefault(r => r.ReportId == reportId);
            if (report == null || report.ReportFileData == null || report.ReportFileData.Length == 0)
            {
                return NotFound("Report not found or file missing.");
            }

            var fileName = report.FileName ?? $"Report_{report.ReportId}.pdf";
            return File(report.ReportFileData, "application/pdf", fileName);
        }


        [HttpGet]
        public IActionResult MedicalHistory()
        {
            var email = HttpContext.Session.GetString("PatientEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("PatientLogin");

            var patient = _context.Patients
                .Include(p => p.LabReports)
                .Include(p => p.Appointments).ThenInclude(a => a.Doctor).ThenInclude(d => d.User)
                .FirstOrDefault(p => p.User.Email == email);

            return PartialView(patient);
        }
        [HttpGet]
        public IActionResult BillingHistoryPartial()
        {
            var email = HttpContext.Session.GetString("PatientEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("PatientLogin");

            var patient = _context.Patients
                .Include(p => p.Bills)
                .FirstOrDefault(p => p.User.Email == email);

            if (patient == null)
                return RedirectToAction("PatientLogin");

            var billingHistory = patient.Bills
                .OrderByDescending(b => b.BillDate)
                .ToList();

            return PartialView("_BillingHistoryPartial", billingHistory);
        }


        [HttpGet]
        public IActionResult PatientProfile()
        {
            var email = HttpContext.Session.GetString("PatientEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("PatientLogin");

            var patient = _context.Patients
                .Include(p => p.User)
                .FirstOrDefault(p => p.User.Email == email);

            return View("PatientProfile", patient); // Full view
        }

        [HttpGet]
        public IActionResult PatientProfilePartial()
        {
            var email = HttpContext.Session.GetString("PatientEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("PatientLogin");

            var patient = _context.Patients
                .Include(p => p.User)
                .FirstOrDefault(p => p.User.Email == email);

            if (patient == null)
                return RedirectToAction("PatientLogin");

            var model = new PatientProfileViewModel
            {
                PatientId = patient.PatientId,
                UserId = patient.UserId,
                Name = patient.User.Name,
                Email = patient.User.Email,
                Contact = patient.User.Contact,
                Gender = patient.User.Gender,
                Address = patient.Address,
                DateOfBirth = patient.DateOfBirth
            };

            return PartialView("_PatientProfile", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(PatientProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please correct the errors and try again.";
                return PartialView("_PatientProfile", model);
            }

            var patient = _context.Patients
                .Include(p => p.User)
                .FirstOrDefault(p => p.PatientId == model.PatientId);

            if (patient == null)
            {
                TempData["ErrorMessage"] = "Patient not found.";
                return RedirectToAction("PatientLogin");
            }

            // Update User
            patient.User.Name = model.Name;
            patient.User.Contact = model.Contact;
            patient.User.Gender = model.Gender;

            if (!string.IsNullOrWhiteSpace(model.PasswordHash))
            {
                var passwordHasher = new PasswordHasher<User>();
                string hashedPassword = passwordHasher.HashPassword(patient.User, model.PasswordHash);

                patient.User.PasswordHash = hashedPassword;
                patient.Password = hashedPassword; // Sync to Patient table
            }

            // Update Patient
            patient.Address = model.Address;
            patient.DateOfBirth = model.DateOfBirth;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Profile updated successfully!";
            return PartialView("_PatientProfile", model);
        }


    [HttpGet]
        public IActionResult MedicalHistoryPartial()
        {
            var email = HttpContext.Session.GetString("PatientEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("PatientLogin");

            var patient = _context.Patients
                .Include(p => p.LabReports)
                .Include(p => p.Appointments).ThenInclude(a => a.Doctor).ThenInclude(d => d.User)
                .FirstOrDefault(p => p.User.Email == email);

            return PartialView("_MedicalHistory", patient);
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("LandingPage", "Hospital");
        }
    }
}
