using CureHospital.Models;
using CureHospital.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<HospitalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHttpClient();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddSession();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<ILabReportService, LabReportService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});


var app = builder.Build();
async Task SeedAdminUserAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

    var existingAdmin = await db.Users.FirstOrDefaultAsync(u => u.Email == "admin@curehospital.com");
    if (existingAdmin == null)
    {
        var admin = new User
        {
            Name = "Nikhil Suresh",
            Gender = "Male",
            Email = "admin@curehospital.com",
            Contact = "9074600897",
            Role = "Admin"
        };

        admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");

        await db.Users.AddAsync(admin);
        await db.SaveChangesAsync();
    }
}



//  Call the seeding method
SeedAdminUserAsync(app).GetAwaiter().GetResult();


app.UseCors("AllowAll");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();


app.UseAuthorization();

app.UseStaticFiles();


app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Hospital}/{action=LandingPage}/{id?}")
    .WithStaticAssets();


app.Run();