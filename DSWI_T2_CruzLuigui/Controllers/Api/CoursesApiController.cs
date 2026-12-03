using DSWI_T2_CruzLuigui.DTOs;
using DSWI_T2_CruzLuigui.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_CruzLuigui.Controllers.Api;

[ApiController]
[Route("api/courses")]
public class CoursesApiController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesApiController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    /// <summary>
    /// Obtiene la lista de todos los cursos registrados.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<CourseResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CourseResponseDto>>> GetAll()
    {
        var courses = await _courseService.GetAllAsync();
        return Ok(courses);
    }

    /// <summary>
    /// Obtiene un curso específico por su ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CourseResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseResponseDto>> GetById(int id)
    {
        var course = await _courseService.GetByIdAsync(id);
        if (course is null)
        {
            return NotFound(new { message = $"No se encontró el curso con ID {id}." });
        }

        return Ok(course);
    }

    /// <summary>
    /// Crea un nuevo curso en la base de datos.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CourseResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CourseResponseDto>> Create([FromBody] CourseCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var created = await _courseService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Actualiza un curso existente por su ID.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CourseResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseResponseDto>> Update(int id, [FromBody] CourseUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updated = await _courseService.UpdateAsync(id, dto);
        if (updated is null)
        {
            return NotFound(new { message = $"No se encontró el curso con ID {id}." });
        }

        return Ok(updated);
    }
}
