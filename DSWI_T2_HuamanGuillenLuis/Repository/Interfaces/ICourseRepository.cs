
using DSWI_T2_HuamanGuillenLuis.Models;

namespace DSWI_T2_HuamanGuillenLuis.Repositories.Interfaces
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync();

        Task<Course?> GetByIdAsync(int id);

        Task AddAsync(Course course);

        Task UpdateAsync(Course course);
    }
}
