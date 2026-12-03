using System.ComponentModel.DataAnnotations;

namespace DSWI_T2_CruzLuigui.ViewModels;

public class StudentCreateViewModel
{
    [Required(ErrorMessage = "El nombre del estudiante es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no debe exceder 100 caracteres.")]
    [Display(Name = "Nombre completo")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de nacimiento")]
    public DateOnly DateOfBirth { get; set; } = new DateOnly(2002, 1, 1);

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
    [StringLength(100, ErrorMessage = "El correo no debe exceder 100 caracteres.")]
    [Display(Name = "Correo electrónico")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Cursos a asignar")]
    public List<int> SelectedCourseIds { get; set; } = new();

    public List<CourseOptionViewModel> AvailableCourses { get; set; } = new();
}
