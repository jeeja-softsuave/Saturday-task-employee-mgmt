using EmployeeManagement.Api.DTOs;

namespace EmployeeManagement.Api.Services;

/// <summary>
/// Contract for department CRUD operations.
/// </summary>
public interface IDepartmentService
{
    Task<List<DepartmentResponseDto>> GetAllAsync();
    Task<DepartmentResponseDto?> GetByIdAsync(int id);
    Task<(DepartmentResponseDto? Department, string? Error)> CreateAsync(CreateDepartmentDto dto);
    Task<(DepartmentResponseDto? Department, string? Error, bool NotFound)> UpdateAsync(int id, UpdateDepartmentDto dto);
    Task<(bool Deleted, string? Error, bool NotFound)> DeleteAsync(int id);
}
