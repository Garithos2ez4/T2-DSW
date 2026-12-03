
using DSWI_T2_HuamanGuillenLuis.Models;
using DSWI_T2_HuamanGuillenLuis.Repositories.Interfaces;
using DSWI_T2_HuamanGuillenLuis.Services.Interfaces;

namespace DSWI_T2_HuamanGuillenLuis.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repository;

        public CourseService(ICourseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Course>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(Course course)
        {
            await _repository.AddAsync(course);
        }

        public async Task UpdateAsync(Course course)
        {
            await _repository.UpdateAsync(course);
        }
    }
}
