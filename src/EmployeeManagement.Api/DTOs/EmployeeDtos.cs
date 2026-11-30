using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.DTOs;

public record EmployeeResponseDto(
    int Id,
    string Name,
    string Email,
    decimal Salary,
    int DepartmentId,
    string DepartmentName);

public class CreateEmployeeDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Salary must be greater than 0.")]
    public decimal Salary { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A valid DepartmentId is required.")]
    public int DepartmentId { get; set; }
}

public class UpdateEmployeeDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Salary must be greater than 0.")]
    public decimal Salary { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A valid DepartmentId is required.")]
    public int DepartmentId { get; set; }
}

public record DepartmentEmployeeGroupDto(
    int DepartmentId,
    string DepartmentName,
    int EmployeeCount,
    decimal AverageSalary,
    List<EmployeeResponseDto> Employees);
