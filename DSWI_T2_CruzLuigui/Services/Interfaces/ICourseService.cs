using DSWI_T2_CruzLuigui.DTOs;

namespace DSWI_T2_CruzLuigui.Services.Interfaces;

public interface ICourseService
{
    Task<List<CourseResponseDto>> GetAllAsync();
    Task<CourseResponseDto?> GetByIdAsync(int id);
    Task<CourseResponseDto> CreateAsync(CourseCreateDto dto);
    Task<CourseResponseDto?> UpdateAsync(int id, CourseUpdateDto dto);
}
