using CureHospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Numerics;

public class AdminDashboardController : Controller
{
    private readonly HospitalDbContext _context;

    public AdminDashboardController(HospitalDbContext context)
    {
        _context = context;
    }

    // Dashboard summary
    public IActionResult AdminDashboard()
    {
        ViewBag.TotalAppointments = _context.Appointments
            .Count(a => a.ScheduleDate.Date == DateTime.Today);

        ViewBag.Departments = new List<string> { "Cardiology", "Orthopedics", "General Medicine", "Pediatrics", "Dermatology", "ENT" };
        return View();
    }

    // AJAX: Get doctors by department
    [HttpGet]
    public IActionResult GetDoctorsByDepartment(string department)
    {
        var doctors = _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Appointments)
            .Where(d => d.Specialization == department)
            .Select(d => new
            {
                name = d.User.Name,
                appointments = d.Appointments.Count(a => a.ScheduleDate.Date == DateTime.Today)
            })
            .ToList();

        return Json(doctors);
    }

    // Add new user
    [HttpPost]
    public IActionResult AddUser([FromForm] string role, [FromForm] string name, [FromForm] string dept,
                                 [FromForm] string email, [FromForm] string contact,
                                 [FromForm] string gender, [FromForm] string password)
    {
        var existingUser = _context.Users.FirstOrDefault(u => u.Email == email);
        if (existingUser != null)
            return Json(new { message = $"User with email \"{email}\" already exists." });
        var passwordHasher = new PasswordHasher<User>();
        var user = new User
        {
            Email = email,
            Name = name,
            Contact = contact,
            Role = role,
            Gender = gender
        };
        user.PasswordHash = passwordHasher.HashPassword(user, password);

        _context.Users.Add(user);
        _context.SaveChanges();

        if (role == "Doctor")
        {
            var doctor = new Doctor
            {
                UserId = user.UserId,
                Specialization = dept
            };
            _context.Doctors.Add(doctor);
        }

        _context.SaveChanges();
        return Json(new { message = $"{role} \"{name}\" added successfully." });
    }

    // Update existing user
    [HttpPost]
    public IActionResult UpdateStaff([FromForm] string email, [FromForm] string name,
                                     [FromForm] string contact, [FromForm] string gender,
                                     [FromForm] string role, [FromForm] string dept)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user == null) return Json(new { message = "User not found." });

        user.Name = name;
        user.Contact = contact;
        user.Gender = gender;
        user.Role = role;

        if (role == "Doctor")
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == user.UserId);
            if (doctor != null)
            {
                doctor.Specialization = dept;
            }
            else
            {
                _context.Doctors.Add(new Doctor { UserId = user.UserId, Specialization = dept });
            }
        }

        _context.SaveChanges();
        return Json(new { message = "User updated successfully." });
    }

    // Delete user by email
    [HttpPost]
    public IActionResult DeleteUser([FromForm] string email)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user == null) return Json(new { message = "User not found." });

        if (user.Role == "Doctor")
        {
            var doctor = _context.Doctors.Include(d => d.Appointments).FirstOrDefault(d => d.UserId == user.UserId);
            if (doctor != null)
            {
                _context.Appointments.RemoveRange(doctor.Appointments);
                _context.Doctors.Remove(doctor);
            }
        }

        _context.Users.Remove(user);
        _context.SaveChanges();
        return Json(new { message = "User deleted successfully." });
    }

    // Staff list view
    public IActionResult StaffList()
    {
        var staff = _context.Users
            .Where(u => u.Role != "Patient" && u.Role!="Admin")
            .ToList();
        return View(staff);
    }

    // Patient list view
    public IActionResult PatientList()
    {
        var today = DateTime.Today;

        var model = _context.Patients
            .Include(p => p.User)
            .Include(p => p.Appointments)
                .ThenInclude(a => a.Doctor)
                    .ThenInclude(d => d.User)
            .Select(p => new PatientAppointmentViewModel
            {
                Name = p.User.Name,
                Email = p.User.Email,
                Appointments = p.Appointments
                    .Where(a => a.ScheduleDate.Date == today)
                    .Select(a => new AppointmentInfo
                    {
                        Time = a.ScheduleDate.Date.Add(a.ScheduleTime),
                        Department = a.Department,
                        DoctorName = a.Doctor.User.Name
                    }).ToList()
            })
            .Where(p => p.Appointments.Any())
            .ToList();

        return View(model);
    }


    public IActionResult AddOrEditStaff(string email = null)
    {
        ViewBag.Departments = new List<string> { "Cardiology", "Orthopedics", "General Medicine", "Pediatrics", "Dermatology", "ENT"};

        if (string.IsNullOrEmpty(email))
            return View(); // Add mode

        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user == null) return View(); // fallback

        // Fetch doctor's specialization if applicable
        string specialization = string.Empty;
        if (user.Role == "Doctor")
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == user.UserId);
            if (doctor != null)
            {
                specialization = doctor.Specialization;
            }
        }

        ViewBag.Specialization = specialization;
        return View(user);
    }
    public IActionResult BillList()
    {
        var bills = _context.BillingSections
            .Include(b => b.Patient)
            .ThenInclude(p => p.User)
            .ToList();

        return View(bills);
    }


}

