
using DSWI_T2_HuamanGuillenLuis.Data;
using DSWI_T2_HuamanGuillenLuis.Models;
using DSWI_T2_HuamanGuillenLuis.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_HuamanGuillenLuis.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAllAsync()
        {
            return await _context.Courses.ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses.FindAsync(id);
        }

        public async Task AddAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }
    }
}
