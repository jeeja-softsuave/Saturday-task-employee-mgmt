using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Services;

/// <summary>
/// In-memory implementation of <see cref="IEmployeeService"/> backed by a <see cref="List{T}"/>
/// and a <see cref="Dictionary{TKey, TValue}"/> for fast ID lookups and LINQ demonstrations.
/// </summary>
public class InMemoryEmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();
    private readonly Dictionary<int, Employee> _employeeById = new();
    private readonly Dictionary<int, Department> _departments = new();
    private int _nextId = 1;

    public InMemoryEmployeeService()
        : this(
            new[]
            {
                new Department(1, "Engineering"),
                new Department(2, "Human Resources"),
                new Department(3, "Finance")
            })
    {
    }

    public InMemoryEmployeeService(
        IEnumerable<Department> departments,
        IEnumerable<Employee>? initialEmployees = null)
    {
        foreach (var dept in departments)
        {
            _departments[dept.Id] = dept;
        }

        if (initialEmployees is not null)
        {
            foreach (var emp in initialEmployees)
            {
                if (_departments.TryGetValue(emp.DepartmentId, out var dept))
                {
                    emp.Department = dept;
                    dept.Employees.Add(emp);
                }

                _employees.Add(emp);
                _employeeById[emp.Id] = emp;
                if (emp.Id >= _nextId)
                {
                    _nextId = emp.Id + 1;
                }
            }
        }
    }

    public Task<List<EmployeeResponseDto>> GetAllAsync()
    {
        var result = _employees
            .Select(MapToDto)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        // Fast O(1) dictionary check paired with LINQ FirstOrDefault/SingleOrDefault
        if (!_employeeById.TryGetValue(id, out _))
        {
            return Task.FromResult<EmployeeResponseDto?>(null);
        }

        var employee = _employees.SingleOrDefault(e => e.Id == id);
        return Task.FromResult(employee is null ? null : MapToDto(employee));
    }

    public Task<(EmployeeResponseDto? Employee, string? Error)> CreateAsync(CreateEmployeeDto dto)
    {
        if (!_departments.TryGetValue(dto.DepartmentId, out var department))
        {
            return Task.FromResult<(EmployeeResponseDto?, string?)>((null, $"Department with ID {dto.DepartmentId} does not exist."));
        }

        if (_employees.Any(e => string.Equals(e.Email, dto.Email, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.FromResult<(EmployeeResponseDto?, string?)>((null, $"An employee with email '{dto.Email}' already exists."));
        }

        var employee = new Employee(_nextId++, dto.Name.Trim(), dto.Email.Trim(), dto.Salary, dto.DepartmentId)
        {
            Department = department
        };

        department.Employees.Add(employee);
        _employees.Add(employee);
        _employeeById[employee.Id] = employee;

        return Task.FromResult<(EmployeeResponseDto?, string?)>((MapToDto(employee), null));
    }

    public Task<(EmployeeResponseDto? Employee, string? Error, bool NotFound)> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        if (!_employeeById.TryGetValue(id, out var existing))
        {
            return Task.FromResult<(EmployeeResponseDto?, string?, bool)>((null, null, true));
        }

        if (!_departments.TryGetValue(dto.DepartmentId, out var newDepartment))
        {
            return Task.FromResult<(EmployeeResponseDto?, string?, bool)>((null, $"Department with ID {dto.DepartmentId} does not exist.", false));
        }

        var emailInUse = _employees.Any(e =>
            e.Id != id && string.Equals(e.Email, dto.Email, StringComparison.OrdinalIgnoreCase));
        if (emailInUse)
        {
            return Task.FromResult<(EmployeeResponseDto?, string?, bool)>((null, $"An employee with email '{dto.Email}' already exists.", false));
        }

        if (existing.DepartmentId != dto.DepartmentId && existing.Department is not null)
        {
            existing.Department.Employees.Remove(existing);
            newDepartment.Employees.Add(existing);
        }

        existing.Name = dto.Name.Trim();
        existing.Email = dto.Email.Trim();
        existing.Salary = dto.Salary;
        existing.DepartmentId = dto.DepartmentId;
        existing.Department = newDepartment;

        return Task.FromResult<(EmployeeResponseDto?, string?, bool)>((MapToDto(existing), null, false));
    }

    public Task<bool> DeleteAsync(int id)
    {
        if (!_employeeById.TryGetValue(id, out var employee))
        {
            return Task.FromResult(false);
        }

        employee.Department?.Employees.Remove(employee);
        _employees.Remove(employee);
        _employeeById.Remove(id);

        return Task.FromResult(true);
    }

    public Task<List<EmployeeResponseDto>> GetByMinSalaryAsync(decimal minSalary)
    {
        var result = _employees
            .Where(e => e.Salary > minSalary)
            .OrderByDescending(e => e.Salary)
            .Select(MapToDto)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<List<string>> GetEmployeeNamesAsync()
    {
        var names = _employees
            .Select(e => e.Name)
            .ToList();

        return Task.FromResult(names);
    }

    public Task<List<EmployeeResponseDto>> GetSortedBySalaryDescendingAsync()
    {
        var sorted = _employees
            .OrderByDescending(e => e.Salary)
            .Select(MapToDto)
            .ToList();

        return Task.FromResult(sorted);
    }

    public Task<List<DepartmentEmployeeGroupDto>> GetGroupedByDepartmentAsync()
    {
        var grouped = _employees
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
                g.Select(MapToDto).ToList()))
            .ToList();

        return Task.FromResult(grouped);
    }

    public Task<bool> ExistsByEmailAsync(string email)
    {
        var exists = _employees.Any(e =>
            string.Equals(e.Email, email, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(exists);
    }

    public Task<int> CountAsync()
    {
        return Task.FromResult(_employees.Count());
    }

    private EmployeeResponseDto MapToDto(Employee employee)
    {
        var departmentName = employee.Department?.DepartmentName
            ?? (_departments.TryGetValue(employee.DepartmentId, out var dept) ? dept.DepartmentName : string.Empty);

        return new EmployeeResponseDto(
            employee.Id,
            employee.Name,
            employee.Email,
            employee.Salary,
            employee.DepartmentId,
            departmentName);
    }
}
