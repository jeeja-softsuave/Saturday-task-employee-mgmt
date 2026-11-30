using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeesController(IEmployeeService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<EmployeeResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _service.GetAllAsync();
        return Ok(employees);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _service.GetByIdAsync(id);
        if (employee is null)
        {
            return NotFound(new { message = $"Employee with ID {id} was not found." });
        }

        return Ok(employee);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        var (employee, error) = await _service.CreateAsync(dto);
        if (error is not null || employee is null)
        {
            return BadRequest(new { message = error ?? "Unable to create employee." });
        }

        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto)
    {
        var (employee, error, notFound) = await _service.UpdateAsync(id, dto);
        if (notFound)
        {
            return NotFound(new { message = $"Employee with ID {id} was not found." });
        }

        if (error is not null || employee is null)
        {
            return BadRequest(new { message = error ?? "Unable to update employee." });
        }

        return Ok(employee);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Employee with ID {id} was not found." });
        }

        return NoContent();
    }

    [HttpGet("filter")]
    [ProducesResponseType(typeof(List<EmployeeResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> FilterBySalary([FromQuery] decimal minSalary = 30000)
    {
        var employees = await _service.GetByMinSalaryAsync(minSalary);
        return Ok(employees);
    }

    [HttpGet("names")]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNames()
    {
        var names = await _service.GetEmployeeNamesAsync();
        return Ok(names);
    }

    [HttpGet("sorted-by-salary")]
    [ProducesResponseType(typeof(List<EmployeeResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSortedBySalary()
    {
        var employees = await _service.GetSortedBySalaryDescendingAsync();
        return Ok(employees);
    }

    [HttpGet("grouped-by-department")]
    [ProducesResponseType(typeof(List<DepartmentEmployeeGroupDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGroupedByDepartment()
    {
        var groups = await _service.GetGroupedByDepartmentAsync();
        return Ok(groups);
    }

    [HttpGet("exists")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExistsByEmail([FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(new { message = "Email query parameter is required." });
        }

        var exists = await _service.ExistsByEmailAsync(email);
        return Ok(new { email, exists });
    }

    [HttpGet("count")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> Count()
    {
        var count = await _service.CountAsync();
        return Ok(new { count });
    }
}
