using DSWI_T2_CruzLuigui.ViewModels;

namespace DSWI_T2_CruzLuigui.Services.Interfaces;

public interface IStudentService
{
    Task<List<StudentListItemViewModel>> GetAllWithCoursesAsync();
    Task<List<CourseOptionViewModel>> GetAvailableCoursesAsync();
    Task<(bool Success, string Message, int? StudentId)> RegisterStudentWithCoursesAsync(StudentCreateViewModel model);
}
