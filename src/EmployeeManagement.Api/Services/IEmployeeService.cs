using EmployeeManagement.Api.DTOs;

namespace EmployeeManagement.Api.Services;

/// <summary>
/// Contract for employee CRUD and LINQ query operations.
/// </summary>
public interface IEmployeeService
{
    Task<List<EmployeeResponseDto>> GetAllAsync();
    Task<EmployeeResponseDto?> GetByIdAsync(int id);
    Task<(EmployeeResponseDto? Employee, string? Error)> CreateAsync(CreateEmployeeDto dto);
    Task<(EmployeeResponseDto? Employee, string? Error, bool NotFound)> UpdateAsync(int id, UpdateEmployeeDto dto);
    Task<bool> DeleteAsync(int id);

    // LINQ filtering, projection, sorting, grouping, and aggregation operations
    Task<List<EmployeeResponseDto>> GetByMinSalaryAsync(decimal minSalary);
    Task<List<string>> GetEmployeeNamesAsync();
    Task<List<EmployeeResponseDto>> GetSortedBySalaryDescendingAsync();
    Task<List<DepartmentEmployeeGroupDto>> GetGroupedByDepartmentAsync();
    Task<bool> ExistsByEmailAsync(string email);
    Task<int> CountAsync();
}
