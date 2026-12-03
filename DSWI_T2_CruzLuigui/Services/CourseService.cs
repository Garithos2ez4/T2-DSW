using DSWI_T2_CruzLuigui.Data;
using DSWI_T2_CruzLuigui.DTOs;
using DSWI_T2_CruzLuigui.Models;
using DSWI_T2_CruzLuigui.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_CruzLuigui.Services;

public class CourseService : ICourseService
{
    private readonly AppDbContext _context;

    public CourseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseResponseDto>> GetAllAsync()
    {
        return await _context.Courses
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => new CourseResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Credit = c.Credit,
                Description = c.Description
            })
            .ToListAsync();
    }

    public async Task<CourseResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Courses
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CourseResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Credit = c.Credit,
                Description = c.Description
            })
            .FirstOrDefaultAsync();
    }

    public async Task<CourseResponseDto> CreateAsync(CourseCreateDto dto)
    {
        var course = new Course
        {
            Name = dto.Name.Trim(),
            Credit = dto.Credit,
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return new CourseResponseDto
        {
            Id = course.Id,
            Name = course.Name,
            Credit = course.Credit,
            Description = course.Description
        };
    }

    public async Task<CourseResponseDto?> UpdateAsync(int id, CourseUpdateDto dto)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null)
        {
            return null;
        }

        course.Name = dto.Name.Trim();
        course.Credit = dto.Credit;
        course.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();

        await _context.SaveChangesAsync();

        return new CourseResponseDto
        {
            Id = course.Id,
            Name = course.Name,
            Credit = course.Credit,
            Description = course.Description
        };
    }
}
