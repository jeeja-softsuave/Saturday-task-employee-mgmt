using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Services;

/// <summary>
/// Entity Framework Core backed implementation of <see cref="IEmployeeService"/>.
/// </summary>
public class EmployeeService : IEmployeeService
{
    private readonly ApplicationDbContext _context;

    public EmployeeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeResponseDto>> GetAllAsync()
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .OrderBy(e => e.Id)
            .Select(e => new EmployeeResponseDto(
                e.Id,
                e.Name,
                e.Email,
                e.Salary,
                e.DepartmentId,
                e.Department != null ? e.Department.DepartmentName : string.Empty))
            .ToListAsync();
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Where(e => e.Id == id)
            .Select(e => new EmployeeResponseDto(
                e.Id,
                e.Name,
                e.Email,
                e.Salary,
                e.DepartmentId,
                e.Department != null ? e.Department.DepartmentName : string.Empty))
            .FirstOrDefaultAsync();
    }

    public async Task<(EmployeeResponseDto? Employee, string? Error)> CreateAsync(CreateEmployeeDto dto)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == dto.DepartmentId);

        if (department is null)
        {
            return (null, $"Department with ID {dto.DepartmentId} does not exist.");
        }

        var normalizedEmail = dto.Email.Trim();
        var emailExists = await _context.Employees
            .AsNoTracking()
            .AnyAsync(e => e.Email == normalizedEmail);

        if (emailExists)
        {
            return (null, $"An employee with email '{normalizedEmail}' already exists.");
        }

        var employee = new Employee
        {
            Name = dto.Name.Trim(),
            Email = normalizedEmail,
            Salary = dto.Salary,
            DepartmentId = dto.DepartmentId
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        var response = new EmployeeResponseDto(
            employee.Id,
            employee.Name,
            employee.Email,
            employee.Salary,
            employee.DepartmentId,
            department.DepartmentName);

        return (response, null);
    }

    public async Task<(EmployeeResponseDto? Employee, string? Error, bool NotFound)> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee is null)
        {
            return (null, null, true);
        }

        var department = await _context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == dto.DepartmentId);

        if (department is null)
        {
            return (null, $"Department with ID {dto.DepartmentId} does not exist.", false);
        }

        var normalizedEmail = dto.Email.Trim();
        var emailInUse = await _context.Employees
            .AsNoTracking()
            .AnyAsync(e => e.Id != id && e.Email == normalizedEmail);

        if (emailInUse)
        {
            return (null, $"An employee with email '{normalizedEmail}' already exists.", false);
        }

        employee.Name = dto.Name.Trim();
        employee.Email = normalizedEmail;
        employee.Salary = dto.Salary;
        employee.DepartmentId = dto.DepartmentId;

        await _context.SaveChangesAsync();

        var response = new EmployeeResponseDto(
            employee.Id,
            employee.Name,
            employee.Email,
            employee.Salary,
            employee.DepartmentId,
            department.DepartmentName);

        return (response, null, false);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee is null)
        {
            return false;
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<EmployeeResponseDto>> GetByMinSalaryAsync(decimal minSalary)
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Where(e => e.Salary > minSalary)
            .OrderByDescending(e => e.Salary)
            .Select(e => new EmployeeResponseDto(
                e.Id,
                e.Name,
                e.Email,
                e.Salary,
                e.DepartmentId,
                e.Department != null ? e.Department.DepartmentName : string.Empty))
            .ToListAsync();
    }

    public async Task<List<string>> GetEmployeeNamesAsync()
    {
        return await _context.Employees
            .AsNoTracking()
            .OrderBy(e => e.Name)
            .Select(e => e.Name)
            .ToListAsync();
    }

    public async Task<List<EmployeeResponseDto>> GetSortedBySalaryDescendingAsync()
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .OrderByDescending(e => e.Salary)
            .Select(e => new EmployeeResponseDto(
                e.Id,
                e.Name,
                e.Email,
                e.Salary,
                e.DepartmentId,
                e.Department != null ? e.Department.DepartmentName : string.Empty))
            .ToListAsync();
    }

    public async Task<List<DepartmentEmployeeGroupDto>> GetGroupedByDepartmentAsync()
    {
        var employees = await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .ToListAsync();

        return employees
            .GroupBy(e => new
            {
                e.DepartmentId,
                DepartmentName = e.Department?.DepartmentName ?? "Unassigned"
            })
            .Select(g => new DepartmentEmployeeGroupDto(
                g.Key.DepartmentId,
                g.Key.DepartmentName,
                g.Count(),
                g.Average(e => e.Salary),
                g.Select(e => new EmployeeResponseDto(
                    e.Id,
                    e.Name,
                    e.Email,
                    e.Salary,
                    e.DepartmentId,
                    e.Department?.DepartmentName ?? string.Empty))
                .ToList()))
            .ToList();
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        var normalizedEmail = email.Trim();
        return await _context.Employees
            .AsNoTracking()
            .AnyAsync(e => e.Email == normalizedEmail);
    }

    public async Task<int> CountAsync()
    {
        return await _context.Employees
            .AsNoTracking()
            .CountAsync();
    }
}
