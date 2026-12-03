using System.ComponentModel.DataAnnotations;

namespace DSWI_T2_CruzLuigui.DTOs;

public class CourseUpdateDto
{
    [Required(ErrorMessage = "El nombre del curso es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no debe exceder 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "El crédito del curso es obligatorio.")]
    [Range(1, 30, ErrorMessage = "El crédito debe estar entre 1 y 30.")]
    public int Credit { get; set; }

    [StringLength(255, ErrorMessage = "La descripción no debe exceder 255 caracteres.")]
    public string? Description { get; set; }
}
