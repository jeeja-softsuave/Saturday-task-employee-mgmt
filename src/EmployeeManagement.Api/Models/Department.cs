using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Models;

/// <summary>
/// Represents an organizational department that contains employees.
/// </summary>
public class Department
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string DepartmentName { get; set; } = string.Empty;

    public List<Employee> Employees { get; set; } = new();

    public Department() { }

    public Department(int id, string departmentName)
    {
        Id = id;
        DepartmentName = departmentName;
    }
}
