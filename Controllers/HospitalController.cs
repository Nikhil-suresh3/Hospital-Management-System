using Microsoft.AspNetCore.Mvc;
using CureHospital.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;

namespace CureHospital.Controllers
{
    public class HospitalController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly ILabReportService _labReportService;

        public HospitalController(HospitalDbContext context, ILabReportService labReportService)
        {
            _context = context;
            _labReportService = labReportService;
        }

        private Doctor? GetDoctorByUserId(int userId)
        {
            return _context.Doctors
                .Include(d => d.User)
                .FirstOrDefault(d => d.UserId == userId);
        }

        [HttpGet]
        public IActionResult LandingPage()
        {
            ViewBag.HideHeader = true;
            ViewBag.HideFooter = true;
            return View();
        }

        [HttpGet]
        public IActionResult StaffLogin()
        {
           
            return View(new User());
        }

        [HttpPost]

        public IActionResult StaffLogin(string role, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                TempData["ErrorMessage"] = "All fields are required.";
                return RedirectToAction("StaffLogin");
            }

            var matchedUser = _context.Users
                .FirstOrDefault(u => u.Email == username && u.Role.ToLower() == role.ToLower());

            if (matchedUser == null)
            {
                TempData["ErrorMessage"] = "Invalid credentials or role mismatch.";
                return RedirectToAction("StaffLogin");
            }

            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(matchedUser, matchedUser.PasswordHash, password);

            if (result != PasswordVerificationResult.Success)
            {
                TempData["ErrorMessage"] = "Invalid credentials or role mismatch.";
                return RedirectToAction("StaffLogin");
            }

            TempData["SuccessMessage"] = $"Welcome {matchedUser.Name}, you are logged in as {matchedUser.Role}.";

            switch (matchedUser.Role.ToLower())
            {
                case "doctor":
                    var doctor = GetDoctorByUserId(matchedUser.UserId);
                    if (doctor != null)
                        return RedirectToAction("DoctorDashboard", new { userId = doctor.UserId });
                    break;

                case "pharmacist":
                    TempData["PharmacistUserId"] = matchedUser.UserId;
                    return RedirectToAction("PharmacyDashboard", "Pharmacy");

                case "labtechnician":
                    TempData["LabTechUserId"] = matchedUser.UserId;
                    return RedirectToAction("Dashboard", "LabReport");

                default:
                    return RedirectToAction("Dashboard", new { role = matchedUser.Role });
            }

            TempData["ErrorMessage"] = "Role not recognized or doctor record missing.";
            return RedirectToAction("StaffLogin");
        }


        public IActionResult DoctorDashboard(int userId)
        {
            var doctor = GetDoctorByUserId(userId);
            if (doctor == null) return RedirectToAction("StaffLogin");

            var today = DateTime.Today;

            var appointmentsToday = _context.Appointments
                .Include(a => a.Patient).ThenInclude(p => p.User)
                .Where(a => a.DoctorId == doctor.DoctorId && a.ScheduleDate.Date == today)
                .OrderBy(a => a.ScheduleTime)
                .ToList();

            var labReports = _context.LabReports
                .Include(r => r.Patient).ThenInclude(p => p.User)
                .Where(r => r.DoctorId == doctor.DoctorId)
                .OrderByDescending(r => r.ReportId)
                .ToList();

            var model = (doctor, appointmentsToday, labReports);
            ViewBag.Doctor = doctor;
            return View(model);
        }

        public IActionResult DoctorAppointments(int userId, string searchName, DateTime? searchDate)
        {
            var doctor = GetDoctorByUserId(userId);
            if (doctor == null) return RedirectToAction("StaffLogin");

            var appointments = _context.Appointments
                .Include(a => a.Patient).ThenInclude(p => p.User)
                .Where(a => a.DoctorId == doctor.DoctorId);
            if (!string.IsNullOrWhiteSpace(searchName))
            {
                string trimmedName = searchName.Trim().ToLower();
                appointments = appointments.Where(a =>
                    a.Patient != null &&
                    a.Patient.User != null &&
                    a.Patient.User.Name.ToLower().Contains(trimmedName));
            }


            if (searchDate.HasValue)
                appointments = appointments.Where(a => a.ScheduleDate.Date == searchDate.Value.Date);

            ViewBag.Doctor = doctor;
            return View(appointments.OrderByDescending(a => a.ScheduleDate).ToList());
        }


        [HttpGet]
        public IActionResult DoctorLabReports(int userId, string searchName, string testType)
        {
            var doctor = GetDoctorByUserId(userId);
            if (doctor == null) return RedirectToAction("StaffLogin");

            var reports = _labReportService.GetReportsForDoctor(doctor.DoctorId, searchName, testType);

            var vm = new DoctorLabReportsViewModel
            {
                Doctor = doctor,
                Reports = reports,
                SearchName = searchName,
                TestType = testType
            };

            ViewBag.Doctor = doctor;
            return View(vm);
        }




        public IActionResult PatientHistory(int patientId, int userId)
        {
            var doctor = GetDoctorByUserId(userId);
            if (doctor == null) return RedirectToAction("StaffLogin");

            var patient = _context.Patients
                .Include(p => p.User)
                .Include(p => p.Appointments).ThenInclude(a => a.Doctor).ThenInclude(d => d.User)
                .Include(p => p.LabReports).ThenInclude(r => r.Doctor).ThenInclude(d => d.User)
                .FirstOrDefault(p => p.PatientId == patientId);

            if (patient == null) return NotFound();

            ViewBag.Doctor = doctor;
            return View(patient);
        }

        public IActionResult PatientHistoryList(int? patientId, int userId)
        {
            var doctor = GetDoctorByUserId(userId);
            if (doctor == null) return RedirectToAction("StaffLogin");

            var patients = _context.Appointments
    .Where(a => a.DoctorId == doctor.DoctorId)
    .Include(a => a.Patient).ThenInclude(p => p.User)
    .Select(a => a.Patient)
    .Distinct()
    .ToList();


            Patient? selectedPatient = null;

            if (patientId.HasValue)
            {
                selectedPatient = _context.Patients
                    .Include(p => p.User)
                    .Include(p => p.Appointments).ThenInclude(a => a.Doctor).ThenInclude(d => d.User)
                    .Include(p => p.LabReports).ThenInclude(r => r.Doctor).ThenInclude(d => d.User)
                    .FirstOrDefault(p => p.PatientId == patientId.Value);
            }


            ViewBag.Doctor = doctor;
            ViewBag.PatientList = patients;
            return View(selectedPatient);
        }

        public IActionResult DoctorProfile(int userId)
        {
            var doctor = GetDoctorByUserId(userId);
            if (doctor == null) return RedirectToAction("StaffLogin");

            ViewBag.Doctor = doctor;
            return View(doctor);
        }

        [HttpPost]
        public IActionResult UpdateDoctorProfile(Doctor updatedDoctor)
        {
            if (updatedDoctor == null || updatedDoctor.DoctorId == 0)
                return BadRequest("Invalid doctor data.");

            var doctor = _context.Doctors
                .Include(d => d.User)
                .FirstOrDefault(d => d.DoctorId == updatedDoctor.DoctorId);

            if (doctor == null) return NotFound();

            if (doctor.User != null && updatedDoctor.User != null)
            {
                doctor.User.Name = updatedDoctor.User.Name ?? doctor.User.Name;
                doctor.User.Contact = updatedDoctor.User.Contact ?? doctor.User.Contact;

                if (!string.IsNullOrWhiteSpace(updatedDoctor.User.PasswordHash))
                {
                    var passwordHasher = new PasswordHasher<User>();
                    string hashedPassword = passwordHasher.HashPassword(doctor.User, updatedDoctor.User.PasswordHash);
                    doctor.User.PasswordHash = hashedPassword;
                }
            }

            _context.SaveChanges();
            return RedirectToAction("DoctorProfile", new { userId = doctor.UserId });
        }


        [HttpPost]
        public JsonResult FetchLabReports(string query, string doctorEmail)
        {
            var result = _labReportService.FetchReports(query, doctorEmail);
            bool success = result.Any();

            return Json(new { success, reports = result });
        }


        public FileResult ViewLabReport(int reportId)
        {
            return _labReportService.ViewReport(reportId);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            TempData.Clear(); // Clears success/error messages
                              // Optionally clear session or authentication here
            return RedirectToAction("LandingPage", "Hospital");
        }

        public IActionResult Dashboard(string role)
        {
            ViewBag.Role = role ?? "Unknown";
            return View();
        }
    }
}

//---------------------------------------

//using System;
//using System.Linq;
//using CureHospital.Models;
//using CureHospital.Services;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace CureHospital.Controllers
//{
//    public class HospitalController : Controller
//    {
//        private readonly HospitalDbContext _context;
//        private readonly ILabReportService _labReportService;
//        public HospitalController(HospitalDbContext context, ILabReportService labReportService)
//        {
//            _context = context;
//            _labReportService = labReportService;
//        }

//        private Doctor? GetDoctorByUserId(int userId)
//        {
//            return _context.Doctors
//                .Include(d => d.User)
//                .FirstOrDefault(d => d.UserId == userId);
//        }

//        [HttpGet]
//        public IActionResult LandingPage()
//        {
//            ViewBag.HideHeader = true;
//            ViewBag.HideFooter = true;
//            return View();
//        }

//        [HttpGet]
//        public IActionResult StaffLogin()
//        {
//            ViewBag.HideHeader = true;
//            ViewBag.HideFooter = true;
//            return View(new User());
//        }

//        [HttpPost]
//        public IActionResult StaffLogin(string role, string username, string password)
//        {
//            if (string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
//            {
//                TempData["ErrorMessage"] = "All fields are required.";
//                return RedirectToAction("StaffLogin");
//            }

//            var matchedUser = _context.Users
//                .FirstOrDefault(u =>
//                    u.Email == username &&
//                    u.PasswordHash == password &&
//                    u.Role.ToLower() == role.ToLower());

//            if (matchedUser == null)
//            {
//                TempData["ErrorMessage"] = "Invalid credentials or role mismatch.";
//                return RedirectToAction("StaffLogin");
//            }

//            TempData["SuccessMessage"] = $"Welcome {matchedUser.Name}, you are logged in as {matchedUser.Role}.";

//            switch (matchedUser.Role.ToLower())
//            {
//                case "doctor":
//                    var doctor = GetDoctorByUserId(matchedUser.UserId);
//                    if (doctor != null)
//                        return RedirectToAction("DoctorDashboard", new { userId = doctor.UserId });
//                    break;

//                case "pharmacist":
//                    TempData["PharmacistUserId"] = matchedUser.UserId;
//                    return RedirectToAction("PharmacyDashboard", "Pharmacy");

//                case "labtechnician":
//                    TempData["LabTechUserId"] = matchedUser.UserId;
//                    return RedirectToAction("Dashboard", "LabReport");

//                default:
//                    return RedirectToAction("Dashboard", new { role = matchedUser.Role });
//            }

//            TempData["ErrorMessage"] = "Role not recognized or doctor record missing.";
//            return RedirectToAction("StaffLogin");
//        }

//        public IActionResult DoctorDashboard(int userId)
//        {
//            var doctor = GetDoctorByUserId(userId);
//            if (doctor == null) return RedirectToAction("StaffLogin");

//            var today = DateTime.Today;

//            var appointmentsToday = _context.Appointments
//                .Include(a => a.Patient).ThenInclude(p => p.User)
//                .Where(a => a.DoctorId == doctor.DoctorId && a.ScheduleDate.Date == today)
//                .OrderBy(a => a.ScheduleTime)
//                .ToList();

//            var labReports = _context.LabReports
//                .Include(r => r.Patient).ThenInclude(p => p.User)
//                .Where(r => r.DoctorId == doctor.DoctorId)
//                .OrderByDescending(r => r.ReportId)
//                .ToList();

//            var model = (doctor, appointmentsToday, labReports);
//            ViewBag.Doctor = doctor;
//            return View(model);
//        }

//        public IActionResult DoctorAppointments(int userId, string searchName, DateTime? searchDate)
//        {
//            var doctor = GetDoctorByUserId(userId);
//            if (doctor == null) return RedirectToAction("StaffLogin");

//            var appointments = _context.Appointments
//                .Include(a => a.Patient).ThenInclude(p => p.User)
//                .Where(a => a.DoctorId == doctor.DoctorId);

//            if (!string.IsNullOrEmpty(searchName))
//                appointments = appointments
//    .Where(a => a.Patient != null &&
//                a.Patient.User != null &&
//                a.Patient.User.Name.Contains(searchName));


//            if (searchDate.HasValue)
//                appointments = appointments.Where(a => a.ScheduleDate.Date == searchDate.Value.Date);

//            ViewBag.Doctor = doctor;
//            return View(appointments.OrderByDescending(a => a.ScheduleDate).ToList());
//        }


//        [HttpGet]
//        public IActionResult DoctorLabReports(int userId, string searchName, string testType)
//        {
//            var doctor = GetDoctorByUserId(userId);
//            if (doctor == null) return RedirectToAction("StaffLogin");

//            var reports = _labReportService.GetReportsForDoctor(doctor.DoctorId, searchName, testType);

//            ViewBag.Doctor = doctor;
//            ViewBag.SearchName = searchName;
//            ViewBag.TestType = testType;

//            return View(reports);
//        }

//        [HttpPost]
//        public JsonResult FetchLabReports(string query, string doctorEmail)
//        {
//            var result = _labReportService.FetchReports(query, doctorEmail);
//            return Json(new { success = result.Any(), reports = result });
//        }

//        public FileResult ViewLabReport(int reportId)
//        {
//            return _labReportService.ViewReport(reportId);
//        }



//        public IActionResult PatientHistory(int patientId, int userId)
//        {
//            var doctor = GetDoctorByUserId(userId);
//            if (doctor == null) return RedirectToAction("StaffLogin");

//            var patient = _context.Patients
//                .Include(p => p.User)
//                .Include(p => p.Appointments).ThenInclude(a => a.Doctor).ThenInclude(d => d.User)
//                .Include(p => p.LabReports).ThenInclude(r => r.Doctor).ThenInclude(d => d.User)
//                .FirstOrDefault(p => p.PatientId == patientId);

//            if (patient == null) return NotFound();

//            ViewBag.Doctor = doctor;
//            return View(patient);
//        }

//        public IActionResult PatientHistoryList(int? patientId, int userId)
//        {
//            var doctor = GetDoctorByUserId(userId);
//            if (doctor == null) return RedirectToAction("StaffLogin");

//            var patients = _context.Appointments
//    .Where(a => a.DoctorId == doctor.DoctorId)
//    .Include(a => a.Patient).ThenInclude(p => p.User)
//    .Select(a => a.Patient)
//    .Distinct()
//    .ToList();


//            Patient? selectedPatient = null;

//            if (patientId.HasValue)
//            {
//                selectedPatient = _context.Patients
//                    .Include(p => p.User)
//                    .Include(p => p.Appointments).ThenInclude(a => a.Doctor).ThenInclude(d => d.User)
//                    .Include(p => p.LabReports).ThenInclude(r => r.Doctor).ThenInclude(d => d.User)
//                    .FirstOrDefault(p => p.PatientId == patientId.Value);
//            }


//            ViewBag.Doctor = doctor;
//            ViewBag.PatientList = patients;
//            return View(selectedPatient);
//        }

//        public IActionResult DoctorProfile(int userId)
//        {
//            var doctor = GetDoctorByUserId(userId);
//            if (doctor == null) return RedirectToAction("StaffLogin");

//            ViewBag.Doctor = doctor;
//            return View(doctor);
//        }

//        [HttpPost]
//        public IActionResult UpdateDoctorProfile(Doctor updatedDoctor)
//        {
//            if (updatedDoctor == null || updatedDoctor.DoctorId == 0)
//                return BadRequest("Invalid doctor data.");

//            var doctor = _context.Doctors
//                .Include(d => d.User)
//                .FirstOrDefault(d => d.DoctorId == updatedDoctor.DoctorId);

//            if (doctor == null) return NotFound();

//            if (doctor.User != null && updatedDoctor.User != null)
//            {
//                doctor.User.Name = updatedDoctor.User.Name ?? doctor.User.Name;
//                doctor.User.Contact = updatedDoctor.User.Contact ?? doctor.User.Contact;

//                if (!string.IsNullOrWhiteSpace(updatedDoctor.User.PasswordHash))
//                {
//                    doctor.User.PasswordHash = updatedDoctor.User.PasswordHash;
//                }
//            }

//            _context.SaveChanges();
//            return RedirectToAction("DoctorProfile", new { userId = doctor.UserId });
//        }


//        //[HttpPost]
//        //public JsonResult FetchLabReports(string query, string doctorEmail)
//        //{
//        //    var doctor = _context.Doctors.Include(d => d.User)
//        //        .FirstOrDefault(d => d.User.Email == doctorEmail);

//        //    if (doctor == null)
//        //        return Json(new { success = false });

//        //    var reports = _context.LabReports
//        //        .Include(r => r.Patient).ThenInclude(p => p.User)
//        //        .Where(r => r.DoctorId == doctor.DoctorId);

//        //    if (!string.IsNullOrWhiteSpace(query))
//        //    {
//        //        if (int.TryParse(query, out int patientId))
//        //            reports = reports.Where(r => r.PatientId == patientId);
//        //        else
//        //            reports = reports.Where(r => r.Patient.User.Name.Contains(query));
//        //    }

//        //    var result = reports.OrderByDescending(r => r.ReportId)
//        //        .Select(r => new
//        //        {
//        //            reportId = r.ReportId,
//        //            patientName = r.Patient.User.Name,
//        //            testType = r.TestType,
//        //            doctorName = r.Doctor.User.Name,
//        //            fileLink = $"/Hospital/ViewLabReport?reportId={r.ReportId}"
//        //        }).ToList();

//        //    return Json(new { success = true, reports = result });
//        //}

//        //public FileResult ViewLabReport(int reportId)
//        //{
//        //    var report = _context.LabReports
//        //        .Include(r => r.Patient).Include(r => r.Doctor)
//        //        .FirstOrDefault(r => r.ReportId == reportId);

//        //    if (report == null || report.ReportFileData == null || report.ReportFileData.Length == 0)
//        //        return File(Array.Empty<byte>(), "application/pdf", "ReportNotFound.pdf");

//        //    var fileName = report.FileName ?? $"LabReport_{report.ReportId}.pdf";
//        //    return File(report.ReportFileData, "application/pdf", fileName);
//        //}

//        [HttpPost]
//        public IActionResult Logout()
//        {
//            TempData.Clear(); // Clears success/error messages
//                              // Optionally clear session or authentication here
//            return RedirectToAction("LandingPage", "Hospital");
//        }

//        public IActionResult Dashboard(string role)
//        {
//            ViewBag.Role = role ?? "Unknown";
//            return View();
//        }
//    }
//}
