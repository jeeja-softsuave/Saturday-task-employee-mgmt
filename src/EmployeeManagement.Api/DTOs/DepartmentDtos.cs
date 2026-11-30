using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.DTOs;

public record EmployeeSummaryDto(
    int Id,
    string Name,
    string Email,
    decimal Salary);

public record DepartmentResponseDto(
    int Id,
    string DepartmentName,
    int EmployeeCount,
    List<EmployeeSummaryDto> Employees);

public class CreateDepartmentDto
{
    [Required]
    [MaxLength(100)]
    public string DepartmentName { get; set; } = string.Empty;
}

public class UpdateDepartmentDto
{
    [Required]
    [MaxLength(100)]
    public string DepartmentName { get; set; } = string.Empty;
}
