using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Services;

/// <summary>
/// Entity Framework Core backed implementation of <see cref="IDepartmentService"/>.
/// </summary>
public class DepartmentService : IDepartmentService
{
    private readonly ApplicationDbContext _context;

    public DepartmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<DepartmentResponseDto>> GetAllAsync()
    {
        return await _context.Departments
            .AsNoTracking()
            .Include(d => d.Employees)
            .OrderBy(d => d.Id)
            .Select(d => new DepartmentResponseDto(
                d.Id,
                d.DepartmentName,
                d.Employees.Count,
                d.Employees
                    .OrderBy(e => e.Id)
                    .Select(e => new EmployeeSummaryDto(e.Id, e.Name, e.Email, e.Salary))
                    .ToList()))
            .ToListAsync();
    }

    public async Task<DepartmentResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Departments
            .AsNoTracking()
            .Include(d => d.Employees)
            .Where(d => d.Id == id)
            .Select(d => new DepartmentResponseDto(
                d.Id,
                d.DepartmentName,
                d.Employees.Count,
                d.Employees
                    .OrderBy(e => e.Id)
                    .Select(e => new EmployeeSummaryDto(e.Id, e.Name, e.Email, e.Salary))
                    .ToList()))
            .FirstOrDefaultAsync();
    }

    public async Task<(DepartmentResponseDto? Department, string? Error)> CreateAsync(CreateDepartmentDto dto)
    {
        var name = dto.DepartmentName.Trim();
        var exists = await _context.Departments
            .AsNoTracking()
            .AnyAsync(d => d.DepartmentName == name);

        if (exists)
        {
            return (null, $"Department '{name}' already exists.");
        }

        var department = new Department
        {
            DepartmentName = name
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        var response = new DepartmentResponseDto(
            department.Id,
            department.DepartmentName,
            0,
            new List<EmployeeSummaryDto>());

        return (response, null);
    }

    public async Task<(DepartmentResponseDto? Department, string? Error, bool NotFound)> UpdateAsync(int id, UpdateDepartmentDto dto)
    {
        var department = await _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department is null)
        {
            return (null, null, true);
        }

        var name = dto.DepartmentName.Trim();
        var duplicate = await _context.Departments
            .AsNoTracking()
            .AnyAsync(d => d.Id != id && d.DepartmentName == name);

        if (duplicate)
        {
            return (null, $"Department '{name}' already exists.", false);
        }

        department.DepartmentName = name;
        await _context.SaveChangesAsync();

        var response = new DepartmentResponseDto(
            department.Id,
            department.DepartmentName,
            department.Employees.Count,
            department.Employees
                .OrderBy(e => e.Id)
                .Select(e => new EmployeeSummaryDto(e.Id, e.Name, e.Email, e.Salary))
                .ToList());

        return (response, null, false);
    }

    public async Task<(bool Deleted, string? Error, bool NotFound)> DeleteAsync(int id)
    {
        var department = await _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department is null)
        {
            return (false, null, true);
        }

        if (department.Employees.Count > 0)
        {
            return (false, "Cannot delete a department that still has assigned employees.", false);
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
        return (true, null, false);
    }
}
