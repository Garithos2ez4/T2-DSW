using DSWI_T2_CruzLuigui.Data;
using DSWI_T2_CruzLuigui.Services;
using DSWI_T2_CruzLuigui.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurar DbContext con SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Inyección de dependencias (Interfaces y Servicios)
builder.Services.AddScoped<IStudentService, StudentService>();
// builder.Services.AddScoped<ICourseService, CourseService>(); // Oculto (Pregunta 02)

// MVC
builder.Services.AddControllersWithViews();
// builder.Services.AddEndpointsApiExplorer(); // Oculto (Pregunta 02)
// builder.Services.AddSwaggerGen(); // Oculto (Pregunta 02)

var app = builder.Build();

// Pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// app.MapControllers(); // Oculto (Pregunta 02)

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Students}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
