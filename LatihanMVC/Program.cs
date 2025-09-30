using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// --- START: Konfigurasi Authentication Services ---
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme) // Ganti "Cookies" dengan konstanta resmi
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(2);
        options.SlidingExpiration = true;
    });

// Meskipun sudah ada di AddAuthentication, menambahkan ini secara eksplisit tidak masalah
builder.Services.AddAuthorization();
// --- END: Konfigurasi Authentication Services ---


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// 1. Static Files (untuk CSS, JS, Gambar) harus diletakkan di awal
// Asumsi 'MapStaticAssets()' setara atau mengandung fungsionalitas 'UseStaticFiles()'
app.MapStaticAssets();

// 2. UseRouting() - WAJIB diletakkan sebelum UseAuthentication/UseAuthorization
app.UseRouting();

// 3. UseAuthentication() - WAJIB setelah UseRouting()
app.UseAuthentication();

// 4. UseAuthorization() - WAJIB setelah UseAuthentication()
app.UseAuthorization();


// 5. Mapping Controllers/Endpoints
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets(); // Asumsi extension method ini terkait dengan controller mapping

app.Run();