using CureHospital.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class AdminLoginController : Controller
{
    private readonly HospitalDbContext _context;

    public AdminLoginController(HospitalDbContext context)
    {
        _context = context;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(User model)
    {
        if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.PasswordHash))
        {
            ViewBag.LoginMessage = "Please fill all fields.";
            return View(model);
        }

        var user = _context.Users
            .FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == model.PasswordHash && u.Role == "Admin");

        if (user != null)
        {
            TempData["AdminName"] = user.Name;
            // Optionally set session or TempData here
            return RedirectToAction("AdminDashboard", "AdminDashboard");
        }

        ViewBag.LoginMessage = "Invalid credentials.";
        return View(model);
    }
}
