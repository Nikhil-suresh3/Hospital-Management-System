using System.Linq;
using CureHospital.Models;
using Microsoft.AspNetCore.Http;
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

            var user = new User
            {
                Name = model.FullName,
                Email = model.Email,
                Gender = model.Gender,
                Contact = model.Contact,
                PasswordHash = model.Password, // ⚠️ Plain text for local use
                Role = UserRole.Patient.ToString()
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var patient = new Patient
            {
                UserId = user.UserId,
                Address = model.Address,
                DateOfBirth = model.DateOfBirth
            };

            _context.Patients.Add(patient);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Registration successful!";
            return RedirectToAction("PatientLogin");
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
                .FirstOrDefault(u => u.Email == email
                                  && u.PasswordHash == password
                                  && u.Role == UserRole.Patient.ToString());

            if (user != null)
            {
                HttpContext.Session.SetString("PatientEmail", email);
                TempData["SuccessMessage"] = "Login successful!";
                return RedirectToAction("PatientDashboard");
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
        public IActionResult PatientProfile()
        {
            var email = HttpContext.Session.GetString("PatientEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("PatientLogin");

            var patient = _context.Patients
                .Include(p => p.User)
                .FirstOrDefault(p => p.User.Email == email);

            if (patient == null)
                return RedirectToAction("PatientLogin");

            return PartialView("_PatientProfile", patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(Patient updatedPatient)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Details Updated";
                return PartialView("_PatientProfile", updatedPatient);
            }

            var existingPatient = _context.Patients
                .Include(p => p.User)
                .FirstOrDefault(p => p.PatientId == updatedPatient.PatientId);

            if (existingPatient == null)
            {
                TempData["ErrorMessage"] = "Patient not found.";
                return RedirectToAction("PatientLogin");
            }

            existingPatient.User.Name = updatedPatient.User.Name;
            existingPatient.User.Contact = updatedPatient.User.Contact;
            existingPatient.User.Gender = updatedPatient.User.Gender;
            existingPatient.Address = updatedPatient.Address;
            existingPatient.DateOfBirth = updatedPatient.DateOfBirth;

            if (!string.IsNullOrEmpty(updatedPatient.User.PasswordHash))
            {
                existingPatient.User.PasswordHash = updatedPatient.User.PasswordHash;
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Profile updated successfully!";
            return PartialView("_PatientProfile", existingPatient);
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

            return PartialView("_PatientProfile", patient);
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
