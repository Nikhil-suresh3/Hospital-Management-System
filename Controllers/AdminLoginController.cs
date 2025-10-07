using Microsoft.AspNetCore.Mvc;
using CureHospital.Models;
using Microsoft.EntityFrameworkCore;

public class AdminLoginController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string BaseUrl = "https://localhost:7293/api/LoginApi";
    private readonly HospitalDbContext _db;
    public AdminLoginController(HospitalDbContext db, IHttpClientFactory httpClientFactory)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
    }
   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.PostAsJsonAsync($"{BaseUrl}/login", dto);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Invalid credentials");
            return View(dto);
        }

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
        Console.WriteLine(result);
        //if (result == null || string.IsNullOrEmpty(result.Token))
        //{
        //    ModelState.AddModelError("", "Login failed. No token received.");
        //    return View(dto);
        //}
        HttpContext.Session.SetString("JwtToken", result.Token);
        HttpContext.Session.SetString("UserEmail", dto.Email);

        // 🔍 Fetch user from database to get role
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null)
        {
            ModelState.AddModelError("", "User not found");
            
            return View(dto);
        }

        //stroing role on server
        HttpContext.Session.SetString("UserRole", user.Role);
        if (user.Role == "Admin")
        {
            return RedirectToAction("AdminDashboard", "AdminDashboard");
        }

        // Default fallback
        return RedirectToAction("Login");
    }
    public IActionResult Login()
    {
        return View();
    }
}
