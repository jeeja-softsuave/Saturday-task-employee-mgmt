using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Services;

namespace EmployeeManagement.Tests;

public class LinqQueryTests
{
    private static InMemoryEmployeeService CreateSeededService()
    {
        var departments = new[]
        {
            new Department(1, "Engineering"),
            new Department(2, "Finance")
        };

        var employees = new[]
        {
            new Employee(1, "Alice", "alice@company.com", 80000m, 1),
            new Employee(2, "Bob", "bob@company.com", 25000m, 1),
            new Employee(3, "Charlie", "charlie@company.com", 55000m, 2),
            new Employee(4, "Diana", "diana@company.com", 40000m, 2)
        };

        return new InMemoryEmployeeService(departments, employees);
    }

    [Fact]
    public async Task GetAllAndFindById_ShouldReturnExpectedResults()
    {
        // Arrange
        var service = CreateSeededService();

        // Act
        var all = await service.GetAllAsync();
        var found = await service.GetByIdAsync(3);
        var missing = await service.GetByIdAsync(99);

        // Assert
        Assert.Equal(4, all.Count);
        Assert.NotNull(found);
        Assert.Equal("Charlie", found.Name);
        Assert.Null(missing);
    }

    [Fact]
    public async Task FilterBySalaryAndSortDescending_ShouldReturnMatchingEmployeesInOrder()
    {
        // Arrange
        var service = CreateSeededService();

        // Act
        var highEarners = await service.GetByMinSalaryAsync(30000m);
        var sortedAll = await service.GetSortedBySalaryDescendingAsync();

        // Assert
        Assert.Equal(3, highEarners.Count);
        Assert.Equal(new[] { "Alice", "Charlie", "Diana" }, highEarners.Select(e => e.Name));
        Assert.Equal(new[] { 80000m, 55000m, 40000m, 25000m }, sortedAll.Select(e => e.Salary));
    }

    [Fact]
    public async Task SelectNamesGroupAnyAndCount_ShouldExecuteLinqQueriesCorrectly()
    {
        // Arrange
        var service = CreateSeededService();

        // Act
        var names = await service.GetEmployeeNamesAsync();
        var groups = await service.GetGroupedByDepartmentAsync();
        var exists = await service.ExistsByEmailAsync("alice@company.com");
        var notExists = await service.ExistsByEmailAsync("nobody@company.com");
        var count = await service.CountAsync();

        // Assert
        Assert.Equal(new[] { "Alice", "Bob", "Charlie", "Diana" }, names);
        Assert.Equal(2, groups.Count);

        var engGroup = groups.Single(g => g.DepartmentName == "Engineering");
        Assert.Equal(2, engGroup.EmployeeCount);
        Assert.Equal(52500m, engGroup.AverageSalary);

        Assert.True(exists);
        Assert.False(notExists);
        Assert.Equal(4, count);
    }
}
