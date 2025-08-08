using CryptoApp.Models;
using CryptoApp.Services;
using CryptoApp;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Redirige si el usuario no está autenticado
        options.AccessDeniedPath = "/Account/AccessDenied"; // Redirige si no tiene permisos
        options.ExpireTimeSpan = TimeSpan.FromMinutes(1); // Expira en 30 minutos
        options.SlidingExpiration = true; // Renueva la cookie si hay actividad
    });

// Cargar configuración desde appsettings.json
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));


// Configurar la sesión correctamente
builder.Services.AddDistributedMemoryCache(); // Necesario para almacenar sesiones en memoria
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tiempo de expiración de sesión
    options.Cookie.HttpOnly = true; // Seguridad contra ataques XSS
    options.Cookie.IsEssential = true; // Para que funcione en GDPR
});

// Add services to the container.
builder.Services.AddControllersWithViews(); // Configuración básica para controladores y vistas
builder.Services.AddScoped<TemplateService>();

// Agregar HttpContextAccessor para manejar sesión en servicios
builder.Services.AddHttpContextAccessor();

// Agregar soporte para TempData con Session
builder.Services.AddControllersWithViews()
    .AddSessionStateTempDataProvider();
builder.Services.AddSession(); // Agregar soporte para sesiones

builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configura el contexto de base de datos
builder.Services.AddDbContext<CryptoDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


// Configura el servicio de correo con SmtpSettings
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddTransient<IEmailService, EmailService>();


var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CryptoDbContext>();
    SeedData.Initialize(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // Configuración de HSTS para entornos no de desarrollo
    app.UseHsts();
}

app.UseHttpsRedirection(); // Redirige automáticamente las solicitudes HTTP a HTTPS
app.UseStaticFiles(); // Habilita el uso de archivos estáticos como CSS, JS, imágenes, etc.

app.UseRouting(); // Configuración de rutas
app.UseSession(); // Habilita el middleware de sesión (importante para TempData)
app.UseAuthentication(); // ❗ IMPORTANTE: Llamar antes de Authorization
app.UseAuthorization(); // Middleware para autorización

// Configuración de rutas para controladores
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();