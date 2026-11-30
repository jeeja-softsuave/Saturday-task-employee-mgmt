using EmployeeManagement.Api.Controllers;
using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Tests;

public class EfCoreServicesAndControllersTests
{
    private static ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task EmployeeService_WithEfCore_ShouldCreateRetrieveWithDepartmentUpdateAndDelete()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        var dept = new Department { DepartmentName = "Engineering" };
        context.Departments.Add(dept);
        await context.SaveChangesAsync();

        IEmployeeService service = new EmployeeService(context);

        // Act - Create
        var (created, error) = await service.CreateAsync(new CreateEmployeeDto
        {
            Name = "Jane Smith",
            Email = "jane@company.com",
            Salary = 92000m,
            DepartmentId = dept.Id
        });

        // Assert - Create & GetById (with Include)
        Assert.Null(error);
        Assert.NotNull(created);
        Assert.Equal("Engineering", created.DepartmentName);

        var fetched = await service.GetByIdAsync(created.Id);
        Assert.NotNull(fetched);
        Assert.Equal("Jane Smith", fetched.Name);
        Assert.Equal("Engineering", fetched.DepartmentName);

        // Act - Update
        var (updated, updateError, notFound) = await service.UpdateAsync(created.Id, new UpdateEmployeeDto
        {
            Name = "Jane Doe",
            Email = "jane.doe@company.com",
            Salary = 98000m,
            DepartmentId = dept.Id
        });

        // Assert - Update
        Assert.False(notFound);
        Assert.Null(updateError);
        Assert.NotNull(updated);
        Assert.Equal("Jane Doe", updated.Name);
        Assert.Equal(98000m, updated.Salary);

        // Act - Delete
        var deleted = await service.DeleteAsync(created.Id);
        var count = await service.CountAsync();

        // Assert - Delete
        Assert.True(deleted);
        Assert.Equal(0, count);
    }

    [Fact]
    public async Task DepartmentService_ShouldPreventDeletingDepartmentWithEmployees()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        IDepartmentService departmentService = new DepartmentService(context);
        IEmployeeService employeeService = new EmployeeService(context);

        var (dept, _) = await departmentService.CreateAsync(new CreateDepartmentDto { DepartmentName = "Finance" });
        Assert.NotNull(dept);

        await employeeService.CreateAsync(new CreateEmployeeDto
        {
            Name = "Mark",
            Email = "mark@company.com",
            Salary = 60000m,
            DepartmentId = dept.Id
        });

        // Act
        var (deleted, error, notFound) = await departmentService.DeleteAsync(dept.Id);

        // Assert
        Assert.False(notFound);
        Assert.False(deleted);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task EmployeesController_ShouldReturnExpectedHttpStatusCodes()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        var dept = new Department { DepartmentName = "Operations" };
        context.Departments.Add(dept);
        await context.SaveChangesAsync();

        var service = new EmployeeService(context);
        var controller = new EmployeesController(service);

        // Act & Assert - GetById when missing returns 404 NotFound
        var notFoundResult = await controller.GetById(999);
        Assert.IsType<NotFoundObjectResult>(notFoundResult);

        // Act & Assert - Create returns 201 CreatedAtAction
        var createResult = await controller.Create(new CreateEmployeeDto
        {
            Name = "Sam",
            Email = "sam@company.com",
            Salary = 70000m,
            DepartmentId = dept.Id
        });
        var createdAt = Assert.IsType<CreatedAtActionResult>(createResult);
        var createdDto = Assert.IsType<EmployeeResponseDto>(createdAt.Value);
        Assert.Equal("Sam", createdDto.Name);

        // Act & Assert - GetAll returns 200 Ok
        var getAllResult = await controller.GetAll();
        var okAll = Assert.IsType<OkObjectResult>(getAllResult);
        var list = Assert.IsType<List<EmployeeResponseDto>>(okAll.Value);
        Assert.Single(list);

        // Act & Assert - Delete returns 204 NoContent
        var deleteResult = await controller.Delete(createdDto.Id);
        Assert.IsType<NoContentResult>(deleteResult);
    }

    [Fact]
    public async Task DepartmentsController_ShouldSupportCrudEndpoints()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        var service = new DepartmentService(context);
        var controller = new DepartmentsController(service);

        // Act - Post
        var createResult = await controller.Create(new CreateDepartmentDto { DepartmentName = "Marketing" });
        var createdAt = Assert.IsType<CreatedAtActionResult>(createResult);
        var createdDto = Assert.IsType<DepartmentResponseDto>(createdAt.Value);

        // Act - GetById
        var getResult = await controller.GetById(createdDto.Id);
        var okGet = Assert.IsType<OkObjectResult>(getResult);
        var fetchedDto = Assert.IsType<DepartmentResponseDto>(okGet.Value);
        Assert.Equal("Marketing", fetchedDto.DepartmentName);

        // Act - Put
        var updateResult = await controller.Update(createdDto.Id, new UpdateDepartmentDto { DepartmentName = "Growth" });
        var okUpdate = Assert.IsType<OkObjectResult>(updateResult);
        var updatedDto = Assert.IsType<DepartmentResponseDto>(okUpdate.Value);
        Assert.Equal("Growth", updatedDto.DepartmentName);

        // Act - Delete
        var deleteResult = await controller.Delete(createdDto.Id);
        Assert.IsType<NoContentResult>(deleteResult);
    }
}
