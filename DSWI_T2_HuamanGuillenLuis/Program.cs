using DSWI_T2_HuamanGuillenLuis.Data;
using DSWI_T2_HuamanGuillenLuis.Repositories;
using DSWI_T2_HuamanGuillenLuis.Repositories.Interfaces;
using DSWI_T2_HuamanGuillenLuis.Services;
using DSWI_T2_HuamanGuillenLuis.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configurar DbContext con SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ICourseRepository, CourseRepository>();

builder.Services.AddScoped<ICourseService, CourseService>();

var app = builder.Build();

app.MapControllers();
app.Run();
