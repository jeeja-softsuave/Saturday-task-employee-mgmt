using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Api.Models;

/// <summary>
/// Represents an employee belonging to a department.
/// </summary>
public class Employee
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue)]
    public decimal Salary { get; set; }

    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    public Employee() { }

    public Employee(int id, string name, string email, decimal salary, int departmentId)
    {
        Id = id;
        Name = name;
        Email = email;
        Salary = salary;
        DepartmentId = departmentId;
    }
}
