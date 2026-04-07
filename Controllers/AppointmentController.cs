
using CureHospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

namespace CureHospital.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly HospitalDbContext _context;

        public AppointmentController(HospitalDbContext context)
        {
            _context = context;
        }

        //  Login Page
        public IActionResult AppointLogin()
        {
            ViewBag.HideHeader = true;
            ViewBag.HideFooter = true;
            return View();
        }

        //  Login Logic
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Role == "Receptionist");

            if (user != null)
            {
                var hasher = new PasswordHasher<User>();
                var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);

                if (result == PasswordVerificationResult.Success)
                {
                    // Optional: Set TempData or Session
                    return RedirectToAction("AppointRegister");
                }
            }

            ViewBag.Error = "Invalid credentials or unauthorized role";
            return View("AppointLogin");
        }

        //  Appointment Registration Page
        public IActionResult AppointRegister()
        {
            ViewBag.Departments = _context.Doctors
                .Select(d => d.Specialization)
                .Distinct()
                .ToList();

            ViewBag.Doctors = _context.Doctors
                .Include(d => d.User)
                .ToList();

            return View();
        }

        //  Confirm Appointment
        [HttpPost]
        public IActionResult ConfirmAppointment(Appointment appointment, string Gender, string oldUserEmail, string newUserEmail, string Contact, string Address, string DOB, string Password, string paymentMethod)
        {
            string Email = oldUserEmail ?? newUserEmail;
            string patientName = Request.Form["PatientName"];
            bool isExistingPatient = !string.IsNullOrEmpty(oldUserEmail);

            if (string.IsNullOrEmpty(Email))
            {
                TempData["Success"] = "❌ Email is required.";
                return RedirectToAction("AppointRegister");
            }

            appointment.ScheduleTime = DateTime.ParseExact(Request.Form["ScheduleTime"], "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;

            bool slotTaken = _context.Appointments.Any(a =>
                a.DoctorId == appointment.DoctorId &&
                a.ScheduleDate.Date == appointment.ScheduleDate.Date &&
                a.Session == appointment.Session &&
                a.ScheduleTime == appointment.ScheduleTime);

            if (slotTaken)
            {
                TempData["Success"] = "⚠️ This time slot is already booked for the selected doctor.";
                return RedirectToAction("AppointRegister");
            }

            var existingPatient = _context.Patients
                .Include(p => p.User)
                .FirstOrDefault(p => p.User.Email == Email);
            if (isExistingPatient && existingPatient == null)
            {
                TempData["Success"] = "❌ No patient found with this email.";
                return RedirectToAction("AppointRegister");
            }

            int patientId;

            if (existingPatient == null)
            {
                var dob = DateTime.Parse(DOB);
                var passwordHasher = new PasswordHasher<User>();

                var user = new User
                {
                    Name = patientName,
                    Gender = Gender,
                    Email = Email,
                    Contact = Contact,
                    Role = "Patient"
                };

                string hashedPassword = passwordHasher.HashPassword(user, Password);
                user.PasswordHash = hashedPassword;

                _context.Users.Add(user);
                _context.SaveChanges();

                var patient = new Patient
                {
                    UserId = user.UserId,
                    DateOfBirth = dob,
                    Address = Address,
                    Password = hashedPassword
                };

                _context.Patients.Add(patient);
                _context.SaveChanges();

                patientId = patient.PatientId;

                appointment.PatientId = patientId;
                appointment.Gender = user.Gender;
                appointment.PatientName = patientName;
                appointment.Age = CalculateAge(dob);
            }
            else
            {
                patientId = existingPatient.PatientId;

                appointment.PatientId = patientId;
                appointment.Gender = existingPatient.User.Gender;
                appointment.PatientName = existingPatient.User.Name;
                appointment.Age = CalculateAge(existingPatient.DateOfBirth);
            }

            //  Prevent patient from double-booking same time slot
            bool patientSlotTaken = _context.Appointments.Any(a =>
                a.PatientId == patientId &&
                a.ScheduleDate.Date == appointment.ScheduleDate.Date &&
                a.Session == appointment.Session &&
                a.ScheduleTime == appointment.ScheduleTime);

            if (patientSlotTaken)
            {
                TempData["Success"] = "⚠️ Patient already have an appointment at this time.";
                return RedirectToAction("AppointRegister");
            }

            appointment.ConsultationFee = 300;
            appointment.Department = _context.Doctors
                .Where(d => d.DoctorId == appointment.DoctorId)
                .Select(d => d.Specialization)
                .FirstOrDefault() ?? "Unknown";

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            var bill = new BillingSection
            {
                PatientId = appointment.PatientId,
                PatientName = appointment.PatientName,
                BillType = BillType.Appointment.ToString(),
                PaymentMethod = paymentMethod,
                PayStatus = PayStatus.Paid.ToString(),
                Amount = 300,
                BillDate = DateTime.Now
            };

            _context.BillingSections.Add(bill);
            _context.SaveChanges();

            TempData["Success"] = "✅ Appointment booked successfully!";
            return RedirectToAction("AppointRegister");
        }

        //  Age Calculation
        private int CalculateAge(DateTime dob)
        {
            var today = DateTime.Today;
            var age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age)) age--;
            return age;
        }

        //  Load Doctors by Department
        [HttpGet]
        public JsonResult GetDoctorsByDepartment(string department)
        {
            var doctors = _context.Doctors
                .Include(d => d.User)
                .Where(d => d.Specialization == department)
                .Select(d => new
                {
                    d.DoctorId,
                    Name = d.User.Name
                }).ToList();

            return Json(doctors);
        }

        //  Check Slot Availability
        [HttpGet]
        public JsonResult CheckSlotAvailability(int doctorId, DateTime date, string session, string time)
        {
            try
            {
                var parsedTime = DateTime.ParseExact(time, "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;

                bool exists = _context.Appointments.Any(a =>
                    a.DoctorId == doctorId &&
                    a.ScheduleDate.Date == date.Date &&
                    a.Session == session &&
                    a.ScheduleTime == parsedTime);

                return Json(new { exists });
            }
            catch
            {
                return Json(new { exists = false, error = "Invalid time format" });
            }
        }
    }
}


