
//using CureHospital.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Globalization;

//namespace hms.Controllers
//{
//    public class AppointmentController : Controller
//    {
//        private readonly HospitalDbContext _context;

//        public AppointmentController(HospitalDbContext context)
//        {
//            _context = context;
//        }

//        public IActionResult AppointLogin()
//        {
//            ViewBag.HideHeader = true;
//            ViewBag.HideFooter = true;
//            return View();
//        }

//        [HttpPost]
//        public IActionResult Login(string email, string password)
//        {
//            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Role == "Receptionist");

//            if (user != null && user.PasswordHash == password)
//            {
//                return RedirectToAction("AppointRegister");
//            }

//            ViewBag.Error = "Invalid credentials or unauthorized role";
//            return View("AppointLogin");
//        }

//        public IActionResult AppointRegister()
//        {
//            ViewBag.Departments = _context.Doctors
//                .Select(d => d.Specialization)
//                .Distinct()
//                .ToList();

//            ViewBag.Doctors = _context.Doctors
//                .Include(d => d.User)
//                .ToList();

//            return View();
//        }

//        [HttpPost]
//        public IActionResult ConfirmAppointment(Appointment appointment, int? Age, string Gender, string oldUserEmail, string newUserEmail, string Contact, string Address, string DOB, string Password, string paymentMethod)

//        {
//            string Email = oldUserEmail ?? newUserEmail;

//            if (string.IsNullOrEmpty(Email))
//            {
//                TempData["Success"] = "❌ Email is required.";
//                return RedirectToAction("AppointRegister");
//            }

//            appointment.ScheduleTime = DateTime.ParseExact(Request.Form["ScheduleTime"], "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;

//            bool slotTaken = _context.Appointments.Any(a =>
//                a.DoctorId == appointment.DoctorId &&
//                a.ScheduleDate.Date == appointment.ScheduleDate.Date &&
//                a.Session == appointment.Session &&
//                a.ScheduleTime == appointment.ScheduleTime);

//            if (slotTaken)
//            {
//                TempData["Success"] = "⚠️ This time slot is already booked for the selected doctor.";
//                return RedirectToAction("AppointRegister");
//            }

//            var existingPatient = _context.Patients
//                .Include(p => p.User)
//                .FirstOrDefault(p => p.User.Email == Email);

//            if (existingPatient == null)
//            {
//                var user = new User
//                {
//                    Name = Request.Form["PatientName"], // ✅ Capture patient name from form
//                    Gender = Gender,
//                    Email = Email,
//                    Contact = Contact,
//                    Role = "Patient",
//                    PasswordHash = Password // 🔹 No hashing
//                };

//                _context.Users.Add(user);
//                _context.SaveChanges();

//                var patient = new Patient
//                {
//                    UserId = user.UserId,
//                    DateOfBirth = DateTime.Parse(DOB),
//                    Address = Address,
//                    Password = Password
//                };

//                _context.Patients.Add(patient);
//                _context.SaveChanges();

//                appointment.PatientId = patient.PatientId;
//                appointment.Age = CalculateAge(patient.DateOfBirth);
//                appointment.Gender = user.Gender;
//            }
//            else
//            {
//                appointment.PatientId = existingPatient.PatientId;
//                appointment.Age = CalculateAge(existingPatient.DateOfBirth);
//                appointment.Gender = existingPatient.User.Gender;
//            }
//            _context.Appointments.Add(appointment);
//            _context.SaveChanges();
//            //💳 Generate Bill
//            var bill = new BillingSection
//            {
//                        PatientId = appointment.PatientId,
//                        //PatientName = appointment.PatientName,
//                        BillType = BillType.Appointment.ToString(),
//                        PaymentMethod = paymentMethod,
//                        PayStatus = PayStatus.Paid.ToString(),
//                        Amount = 300, // 💰 Fixed appointment fee, or make dynamic if needed
//                        BillDate = DateTime.Now
//            };

//            _context.BillingSections.Add(bill);
//            _context.SaveChanges();

//            TempData["Success"] = "✅ Appointment booked successfully!";
//            return RedirectToAction("AppointRegister");
//        }

//        private int CalculateAge(DateTime dob)
//        {
//            var today = DateTime.Today;
//            var age = today.Year - dob.Year;
//            if (dob.Date > today.AddYears(-age)) age--;
//            return age;
//        }

//        [HttpGet]
//        public JsonResult GetDoctorsByDepartment(string department)
//        {
//            var doctors = _context.Doctors
//                .Include(d => d.User)
//                .Where(d => d.Specialization == department)
//                .Select(d => new
//                {
//                    d.DoctorId,
//                    Name = d.User.Name
//                }).ToList();

//            return Json(doctors);
//        }

//        [HttpGet]
//        public JsonResult CheckSlotAvailability(int doctorId, DateTime date, string session, string time)
//        {
//            try
//            {
//                var parsedTime = DateTime.ParseExact(time, "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;

//                bool exists = _context.Appointments.Any(a =>
//                    a.DoctorId == doctorId &&
//                    a.ScheduleDate.Date == date.Date &&
//                    a.Session == session &&
//                    a.ScheduleTime == parsedTime);

//                return Json(new { exists });
//            }
//            catch
//            {
//                return Json(new { exists = false, error = "Invalid time format" });
//            }
//        }
//    }
//}
//using CureHospital.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Globalization;

//namespace hms.Controllers
//{
//    public class AppointmentController : Controller
//    {
//        private readonly HospitalDbContext _context;

//        public AppointmentController(HospitalDbContext context)
//        {
//            _context = context;
//        }

//        public IActionResult AppointLogin()
//        {
//            ViewBag.HideHeader = true;
//            ViewBag.HideFooter = true;
//            return View();
//        }

//        [HttpPost]
//        public IActionResult Login(string email, string password)
//        {
//            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Role == "Receptionist");

//            if (user != null && user.PasswordHash == password)
//            {
//                return RedirectToAction("AppointRegister");
//            }

//            ViewBag.Error = "Invalid credentials or unauthorized role";
//            return View("AppointLogin");
//        }

//        public IActionResult AppointRegister()
//        {
//            ViewBag.Departments = _context.Doctors
//                .Select(d => d.Specialization)
//                .Distinct()
//                .ToList();

//            ViewBag.Doctors = _context.Doctors
//                .Include(d => d.User)
//                .ToList();

//            return View();
//        }

//        [HttpPost]
//        public IActionResult ConfirmAppointment(Appointment appointment, string Gender, string oldUserEmail, string newUserEmail, string Contact, string Address, string DOB, string Password, string paymentMethod)
//        {
//            string Email = oldUserEmail ?? newUserEmail;
//            string patientName = Request.Form["PatientName"];

//            if (string.IsNullOrEmpty(Email))
//            {
//                TempData["Success"] = "❌ Email is required.";
//                return RedirectToAction("AppointRegister");
//            }

//            appointment.ScheduleTime = DateTime.ParseExact(Request.Form["ScheduleTime"], "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;

//            bool slotTaken = _context.Appointments.Any(a =>
//                a.DoctorId == appointment.DoctorId &&
//                a.ScheduleDate.Date == appointment.ScheduleDate.Date &&
//                a.Session == appointment.Session &&
//                a.ScheduleTime == appointment.ScheduleTime);

//            if (slotTaken)
//            {
//                TempData["Success"] = "⚠️ This time slot is already booked for the selected doctor.";
//                return RedirectToAction("AppointRegister");
//            }

//            var existingPatient = _context.Patients
//                .Include(p => p.User)
//                .FirstOrDefault(p => p.User.Email == Email);

//            if (existingPatient == null)
//            {
//                var user = new User
//                {
//                    Name = patientName,
//                    Gender = Gender,
//                    Email = Email,
//                    Contact = Contact,
//                    Role = "Patient",
//                    PasswordHash = Password
//                };

//                _context.Users.Add(user);
//                _context.SaveChanges();

//                var patient = new Patient
//                {
//                    UserId = user.UserId,
//                    DateOfBirth = DateTime.Parse(DOB),
//                    Address = Address,
//                    Password = Password
//                };

//                _context.Patients.Add(patient);
//                _context.SaveChanges();

//                appointment.PatientId = patient.PatientId;
//                appointment.Gender = user.Gender;
//                appointment.PatientName = patientName;
//            }
//            else
//            {
//                appointment.PatientId = existingPatient.PatientId;
//                appointment.Gender = existingPatient.User.Gender;
//                appointment.PatientName = existingPatient.User.Name;
//            }

//            appointment.ConsultationFee = 300;
//            appointment.Department = _context.Doctors
//                .Where(d => d.DoctorId == appointment.DoctorId)
//                .Select(d => d.Specialization)
//                .FirstOrDefault() ?? "Unknown";

//            _context.Appointments.Add(appointment);
//            _context.SaveChanges();

//            var bill = new BillingSection
//            {
//                PatientId = appointment.PatientId,
//                PatientName = appointment.PatientName,
//                BillType = BillType.Appointment.ToString(),
//                PaymentMethod = paymentMethod,
//                PayStatus = PayStatus.Paid.ToString(),
//                Amount = 300,
//                BillDate = DateTime.Now
//            };

//            _context.BillingSections.Add(bill);
//            _context.SaveChanges();

//            TempData["Success"] = "✅ Appointment booked successfully!";
//            return RedirectToAction("AppointRegister");
//        }

//        [HttpGet]
//        public JsonResult GetDoctorsByDepartment(string department)
//        {
//            var doctors = _context.Doctors
//                .Include(d => d.User)
//                .Where(d => d.Specialization == department)
//                .Select(d => new
//                {
//                    d.DoctorId,
//                    Name = d.User.Name
//                }).ToList();

//            return Json(doctors);
//        }

//        [HttpGet]
//        public JsonResult CheckSlotAvailability(int doctorId, DateTime date, string session, string time)
//        {
//            try
//            {
//                var parsedTime = DateTime.ParseExact(time, "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;

//                bool exists = _context.Appointments.Any(a =>
//                    a.DoctorId == doctorId &&
//                    a.ScheduleDate.Date == date.Date &&
//                    a.Session == session &&
//                    a.ScheduleTime == parsedTime);

//                return Json(new { exists });
//            }
//            catch
//            {
//                return Json(new { exists = false, error = "Invalid time format" });
//            }
//        }
//    }
//}
//using CureHospital.Models;

//using Microsoft.AspNetCore.Mvc;

//using Microsoft.EntityFrameworkCore;

//using System.Globalization;

//namespace hms.Controllers

//{

//    public class AppointmentController : Controller

//    {

//        private readonly HospitalDbContext _context;

//        public AppointmentController(HospitalDbContext context)

//        {

//            _context = context;

//        }

//        // ✅ Login Page

//        public IActionResult AppointLogin()

//        {

//            ViewBag.HideHeader = true;

//            ViewBag.HideFooter = true;

//            return View();

//        }

//        // ✅ Login Logic

//        [HttpPost]

//        public IActionResult Login(string email, string password)

//        {

//            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Role == "Receptionist");

//            if (user != null && user.PasswordHash == password)

//            {

//                return RedirectToAction("AppointRegister");

//            }

//            ViewBag.Error = "Invalid credentials or unauthorized role";

//            return View("AppointLogin");

//        }

//        // ✅ Appointment Registration Page

//        public IActionResult AppointRegister()

//        {

//            ViewBag.Departments = _context.Doctors

//                .Select(d => d.Specialization)

//                .Distinct()

//                .ToList();

//            ViewBag.Doctors = _context.Doctors

//                .Include(d => d.User)

//                .ToList();

//            return View();

//        }

//        // ✅ Confirm Appointment

//        [HttpPost]

//        public IActionResult ConfirmAppointment(Appointment appointment, string Gender, string oldUserEmail, string newUserEmail, string Contact, string Address, string DOB, string Password, string paymentMethod)

//        {

//            string Email = oldUserEmail ?? newUserEmail;

//            string patientName = Request.Form["PatientName"];

//            if (string.IsNullOrEmpty(Email))

//            {

//                TempData["Success"] = "❌ Email is required.";

//                return RedirectToAction("AppointRegister");

//            }

//            appointment.ScheduleTime = DateTime.ParseExact(Request.Form["ScheduleTime"], "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;

//            bool slotTaken = _context.Appointments.Any(a =>

//                a.DoctorId == appointment.DoctorId &&

//                a.ScheduleDate.Date == appointment.ScheduleDate.Date &&

//                a.Session == appointment.Session &&

//                a.ScheduleTime == appointment.ScheduleTime);

//            if (slotTaken)

//            {

//                TempData["Success"] = "⚠️ This time slot is already booked for the selected doctor.";

//                return RedirectToAction("AppointRegister");

//            }

//            var existingPatient = _context.Patients

//                .Include(p => p.User)

//                .FirstOrDefault(p => p.User.Email == Email);

//            if (existingPatient == null)

//            {

//                var dob = DateTime.Parse(DOB);

//                var user = new User

//                {

//                    Name = patientName,

//                    Gender = Gender,

//                    Email = Email,

//                    Contact = Contact,

//                    Role = "Patient",

//                    PasswordHash = Password

//                };

//                _context.Users.Add(user);

//                _context.SaveChanges();

//                var patient = new Patient

//                {

//                    UserId = user.UserId,

//                    DateOfBirth = dob,

//                    Address = Address,

//                    Password = Password

//                };

//                _context.Patients.Add(patient);

//                _context.SaveChanges();

//                appointment.PatientId = patient.PatientId;

//                appointment.Gender = user.Gender;

//                appointment.PatientName = patientName;

//                appointment.Age = CalculateAge(dob);

//            }

//            else

//            {

//                appointment.PatientId = existingPatient.PatientId;

//                appointment.Gender = existingPatient.User.Gender;

//                appointment.PatientName = existingPatient.User.Name;

//                appointment.Age = CalculateAge(existingPatient.DateOfBirth);

//            }

//            appointment.ConsultationFee = 300;

//            appointment.Department = _context.Doctors

//                .Where(d => d.DoctorId == appointment.DoctorId)

//                .Select(d => d.Specialization)

//                .FirstOrDefault() ?? "Unknown";

//            _context.Appointments.Add(appointment);

//            _context.SaveChanges();

//            var bill = new BillingSection

//            {

//                PatientId = appointment.PatientId,

//                PatientName = appointment.PatientName,

//                BillType = BillType.Appointment.ToString(),

//                PaymentMethod = paymentMethod,

//                PayStatus = PayStatus.Paid.ToString(),

//                Amount = 300,

//                BillDate = DateTime.Now

//            };

//            _context.BillingSections.Add(bill);

//            _context.SaveChanges();

//            TempData["Success"] = "✅ Appointment booked successfully!";

//            return RedirectToAction("AppointRegister");

//        }

//        // ✅ Age Calculation

//        private int CalculateAge(DateTime dob)

//        {

//            var today = DateTime.Today;

//            var age = today.Year - dob.Year;

//            if (dob.Date > today.AddYears(-age)) age--;

//            return age;

//        }

//        // ✅ Load Doctors by Department

//        [HttpGet]

//        public JsonResult GetDoctorsByDepartment(string department)

//        {

//            var doctors = _context.Doctors

//                .Include(d => d.User)

//                .Where(d => d.Specialization == department)

//                .Select(d => new

//                {

//                    d.DoctorId,

//                    Name = d.User.Name

//                }).ToList();

//            return Json(doctors);

//        }

//        // ✅ Check Slot Availability

//        [HttpGet]

//        public JsonResult CheckSlotAvailability(int doctorId, DateTime date, string session, string time)

//        {

//            try

//            {

//                var parsedTime = DateTime.ParseExact(time, "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;

//                bool exists = _context.Appointments.Any(a =>

//                    a.DoctorId == doctorId &&

//                    a.ScheduleDate.Date == date.Date &&

//                    a.Session == session &&

//                    a.ScheduleTime == parsedTime);

//                return Json(new { exists });

//            }

//            catch

//            {

//                return Json(new { exists = false, error = "Invalid time format" });

//            }

//        }

//    }

//}
using CureHospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        // ✅ Login Page
        public IActionResult AppointLogin()
        {
            ViewBag.HideHeader = true;
            ViewBag.HideFooter = true;
            return View();
        }

        // ✅ Login Logic
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Role == "Receptionist");

            if (user != null && user.PasswordHash == password)
            {
                return RedirectToAction("AppointRegister");
            }

            ViewBag.Error = "Invalid credentials or unauthorized role";
            return View("AppointLogin");
        }

        // ✅ Appointment Registration Page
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

        // ✅ Confirm Appointment
        [HttpPost]
        public IActionResult ConfirmAppointment(Appointment appointment, string Gender, string oldUserEmail, string newUserEmail, string Contact, string Address, string DOB, string Password, string paymentMethod)
        {
            string Email = oldUserEmail ?? newUserEmail;
            string patientName = Request.Form["PatientName"];

            if (string.IsNullOrEmpty(Email))
            {
                TempData["Success"] = "❌ Email is required.";
                return RedirectToAction("AppointRegister");
            }
            //var scheduleTimeStr = Request.Form["ScheduleTime"];
            //if (string.IsNullOrEmpty(scheduleTimeStr))
            //{
            //    TempData["Success"] = "❌ Schedule time is required.";
            //    return RedirectToAction("AppointRegister");
            //}
            //appointment.ScheduleTime = DateTime.ParseExact(scheduleTimeStr, "hh:mm tt", CultureInfo.InvariantCulture).TimeOfDay;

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

            if (existingPatient == null)
            {
                var dob = DateTime.Parse(DOB);
                var user = new User
                {
                    Name = patientName,
                    Gender = Gender,
                    Email = Email,
                    Contact = Contact,
                    Role = "Patient",
                    PasswordHash = Password
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                var patient = new Patient
                {
                    UserId = user.UserId,
                    DateOfBirth = dob,
                    Address = Address,
                    Password = Password
                };

                _context.Patients.Add(patient);
                _context.SaveChanges();

                appointment.PatientId = patient.PatientId;
                appointment.Gender = user.Gender;
                appointment.PatientName = patientName;
                appointment.Age = CalculateAge(dob);
            }
            else
            {
                appointment.PatientId = existingPatient.PatientId;
                appointment.Gender = existingPatient.User.Gender;
                appointment.PatientName = existingPatient.User.Name;
                appointment.Age = CalculateAge(existingPatient.DateOfBirth);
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

        // ✅ Age Calculation
        private int CalculateAge(DateTime dob)
        {
            var today = DateTime.Today;
            var age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age)) age--;
            return age;
        }

        // ✅ Load Doctors by Department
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

        // ✅ Check Slot Availability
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


