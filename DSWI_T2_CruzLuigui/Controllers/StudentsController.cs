using DSWI_T2_CruzLuigui.Services.Interfaces;
using DSWI_T2_CruzLuigui.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_CruzLuigui.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var students = await _studentService.GetAllWithCoursesAsync();
        return View(students);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new StudentCreateViewModel
        {
            AvailableCourses = await _studentService.GetAvailableCoursesAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentCreateViewModel model)
    {
        if (model.SelectedCourseIds is null || model.SelectedCourseIds.Count == 0)
        {
            ModelState.AddModelError(nameof(model.SelectedCourseIds), "Debe seleccionar al menos un curso.");
        }

        if (!ModelState.IsValid)
        {
            model.AvailableCourses = await _studentService.GetAvailableCoursesAsync();
            return View(model);
        }

        var result = await _studentService.RegisterStudentWithCoursesAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            model.AvailableCourses = await _studentService.GetAvailableCoursesAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
