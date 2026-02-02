using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using MVC_ONLINE_TICARI_OTOMASYON.Services;
using MVC_ONLINE_TICARI_OTOMASYON.Models;

var builder = WebApplication.CreateBuilder(args);

// Session configuration
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Authentication configuration
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.LogoutPath = "/Login/Logout";
        options.AccessDeniedPath = "/Error/Page403";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

// ==========================================
// ENTITY FRAMEWORK CORE 9.0 - DbContext Kaydı
// ==========================================

// EF Core DbContext - Scoped olarak kaydedilir
// MS SQL Bağlantısı ve EF Core Code First Yapılandırması
builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(
        "Server=MUCAHIT\\SQLEXPRESS;Database=mvcdb;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True"));



builder.Services.AddScoped<IKategoriService, KategoriService>();

builder.Services.AddScoped<IIstatistikService, IstatistikService>();

// ==========================================

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Veri Tohumlama (Data Seeding)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<Context>();
        DbInitializer.Seed(context);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Veri eklenirken hata: " + ex.Message);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Index");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Area routing
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
