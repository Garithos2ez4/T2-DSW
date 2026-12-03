using DSWI_T2_HuamanGuillenLuis.Data;
using DSWI_T2_HuamanGuillenLuis.Repositories;
using DSWI_T2_HuamanGuillenLuis.Repositories.Interfaces;
using DSWI_T2_HuamanGuillenLuis.Services;
using DSWI_T2_HuamanGuillenLuis.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"))
    );

builder.Services.AddScoped<ICourseRepository, CourseRepository>();

builder.Services.AddScoped<ICourseService, CourseService>();

// Add services to the container.

var app = builder.Build();

app.MapControllers();
app.Run();
