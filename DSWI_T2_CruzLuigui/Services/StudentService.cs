using DSWI_T2_CruzLuigui.Data;
using DSWI_T2_CruzLuigui.Models;
using DSWI_T2_CruzLuigui.Services.Interfaces;
using DSWI_T2_CruzLuigui.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_CruzLuigui.Services;

public class StudentService : IStudentService
{
    private readonly AppDbContext _context;
    private readonly ILogger<StudentService> _logger;

    public StudentService(AppDbContext context, ILogger<StudentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<StudentListItemViewModel>> GetAllWithCoursesAsync()
    {
        return await _context.Students
            .AsNoTracking()
            .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
            .OrderByDescending(s => s.Id)
            .Select(s => new StudentListItemViewModel
            {
                Id = s.Id,
                Name = s.Name,
                DateOfBirth = s.DateOfBirth,
                Email = s.Email,
                Courses = s.StudentCourses
                    .OrderBy(sc => sc.Course.Name)
                    .Select(sc => $"{sc.Course.Name} ({sc.Course.Credit} cr.)")
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<List<CourseOptionViewModel>> GetAvailableCoursesAsync()
    {
        return await _context.Courses
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CourseOptionViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Credit = c.Credit,
                Description = c.Description
            })
            .ToListAsync();
    }

    public async Task<(bool Success, string Message, int? StudentId)> RegisterStudentWithCoursesAsync(StudentCreateViewModel model)
    {
        var distinctCourseIds = model.SelectedCourseIds.Distinct().ToList();
        if (distinctCourseIds.Count == 0)
        {
            return (false, "Debe seleccionar al menos un curso para asignar al estudiante.", null);
        }

        var normalizedEmail = model.Email.Trim();
        var emailExists = await _context.Students
            .AsNoTracking()
            .AnyAsync(s => s.Email == normalizedEmail);

        if (emailExists)
        {
            return (false, $"Ya existe un estudiante registrado con el correo '{normalizedEmail}'.", null);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Paso 1: Insertar el estudiante y guardar para obtener su Id autogenerado
            var student = new Student
            {
                Name = model.Name.Trim(),
                DateOfBirth = model.DateOfBirth,
                Email = normalizedEmail
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            // Verificar los IDs recibidos después de guardar el estudiante,
            // pero antes de confirmar la transacción.
            var existingCourseIds = await _context.Courses
                .Where(c => distinctCourseIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync();

            var missingCourseIds = distinctCourseIds.Except(existingCourseIds).ToList();
            if (missingCourseIds.Count > 0)
            {
                throw new InvalidOperationException(
                    $"Uno o más cursos seleccionados no existen en la base de datos. IDs: {string.Join(", ", missingCourseIds)}.");
            }

            // Paso 2: Insertar las asignaciones en StudentCourses dentro de la misma transacción
            var assignments = distinctCourseIds.Select(courseId => new StudentCourse
            {
                StudentId = student.Id,
                CourseId = courseId
            }).ToList();

            _context.StudentCourses.AddRange(assignments);
            await _context.SaveChangesAsync();

            // Paso 3: Confirmar ambas operaciones atómicamente
            await transaction.CommitAsync();

            return (true, $"Estudiante '{student.Name}' registrado con {assignments.Count} curso(s) asignado(s).", student.Id);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            // El rollback revierte SQL Server, pero no el estado de las entidades en EF Core.
            _context.ChangeTracker.Clear();
            _logger.LogError(ex,
                "Error al registrar al estudiante. Se realizó Rollback. IDs de cursos recibidos: {CourseIds}",
                string.Join(", ", distinctCourseIds));
            return (false, $"No se pudo completar el registro. Se revirtió la transacción: {ex.Message}", null);
        }
    }
}
