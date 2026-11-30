using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _service;

    public DepartmentsController(IDepartmentService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<DepartmentResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var departments = await _service.GetAllAsync();
        return Ok(departments);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DepartmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var department = await _service.GetByIdAsync(id);
        if (department is null)
        {
            return NotFound(new { message = $"Department with ID {id} was not found." });
        }

        return Ok(department);
    }

    [HttpPost]
    [ProducesResponseType(typeof(DepartmentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentDto dto)
    {
        var (department, error) = await _service.CreateAsync(dto);
        if (error is not null || department is null)
        {
            return BadRequest(new { message = error ?? "Unable to create department." });
        }

        return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DepartmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDepartmentDto dto)
    {
        var (department, error, notFound) = await _service.UpdateAsync(id, dto);
        if (notFound)
        {
            return NotFound(new { message = $"Department with ID {id} was not found." });
        }

        if (error is not null || department is null)
        {
            return BadRequest(new { message = error ?? "Unable to update department." });
        }

        return Ok(department);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var (deleted, error, notFound) = await _service.DeleteAsync(id);
        if (notFound)
        {
            return NotFound(new { message = $"Department with ID {id} was not found." });
        }

        if (!deleted)
        {
            return Conflict(new { message = error ?? "Unable to delete department." });
        }

        return NoContent();
    }
}
