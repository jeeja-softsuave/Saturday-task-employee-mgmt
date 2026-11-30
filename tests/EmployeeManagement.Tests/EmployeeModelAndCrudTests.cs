using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Services;

namespace EmployeeManagement.Tests;

public class EmployeeModelAndCrudTests
{
    [Fact]
    public void EmployeeName_ShouldMatchExpectedValue()
    {
        // Arrange
        var employee = new Employee { Id = 1, Name = "John" };

        // Act
        var result = employee.Name;

        // Assert
        Assert.Equal("John", result);
    }

    [Fact]
    public void Constructors_ShouldInitializeEmployeeAndDepartmentProperties()
    {
        // Arrange & Act
        var department = new Department(10, "Engineering");
        var employee = new Employee(1, "Alice", "alice@example.com", 75000m, department.Id);
        department.Employees.Add(employee);

        // Assert
        Assert.Equal(10, department.Id);
        Assert.Equal("Engineering", department.DepartmentName);
        Assert.Single(department.Employees);
        Assert.Equal("Alice", employee.Name);
        Assert.Equal("alice@example.com", employee.Email);
        Assert.Equal(75000m, employee.Salary);
        Assert.Equal(10, employee.DepartmentId);
    }

    [Fact]
    public async Task InMemoryService_CrudOperations_ShouldAddGetUpdateAndDelete()
    {
        // Arrange
        IEmployeeService service = new InMemoryEmployeeService();
        var createDto = new CreateEmployeeDto
        {
            Name = "John Doe",
            Email = "john@company.com",
            Salary = 55000m,
            DepartmentId = 1
        };

        // Act - Create
        var (created, createError) = await service.CreateAsync(createDto);

        // Assert - Create & GetById
        Assert.Null(createError);
        Assert.NotNull(created);
        Assert.Equal("Engineering", created.DepartmentName);

        var fetched = await service.GetByIdAsync(created.Id);
        Assert.NotNull(fetched);
        Assert.Equal("John Doe", fetched.Name);

        // Act - Update
        var updateDto = new UpdateEmployeeDto
        {
            Name = "John Updated",
            Email = "john.updated@company.com",
            Salary = 62000m,
            DepartmentId = 2
        };
        var (updated, updateError, notFound) = await service.UpdateAsync(created.Id, updateDto);

        // Assert - Update
        Assert.False(notFound);
        Assert.Null(updateError);
        Assert.NotNull(updated);
        Assert.Equal("John Updated", updated.Name);
        Assert.Equal("Human Resources", updated.DepartmentName);
        Assert.Equal(62000m, updated.Salary);

        // Act - Delete
        var deleted = await service.DeleteAsync(created.Id);
        var afterDelete = await service.GetByIdAsync(created.Id);

        // Assert - Delete
        Assert.True(deleted);
        Assert.Null(afterDelete);
    }

    [Fact]
    public async Task InMemoryService_ShouldRejectInvalidDepartmentAndDuplicateEmail()
    {
        // Arrange
        IEmployeeService service = new InMemoryEmployeeService();
        await service.CreateAsync(new CreateEmployeeDto
        {
            Name = "Alice",
            Email = "alice@company.com",
            Salary = 50000m,
            DepartmentId = 1
        });

        // Act
        var (badDept, badDeptError) = await service.CreateAsync(new CreateEmployeeDto
        {
            Name = "Bob",
            Email = "bob@company.com",
            Salary = 45000m,
            DepartmentId = 999
        });

        var (dupEmail, dupEmailError) = await service.CreateAsync(new CreateEmployeeDto
        {
            Name = "Alice Two",
            Email = "ALICE@company.com",
            Salary = 48000m,
            DepartmentId = 1
        });

        // Assert
        Assert.Null(badDept);
        Assert.NotNull(badDeptError);
        Assert.Null(dupEmail);
        Assert.NotNull(dupEmailError);
    }
}
