
using EmployeeManagementSystem.API.DTOs;
using EmployeeManagementSystem.API.Interfaces;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementSystem.API.Models;

namespace EmployeeManagementSystem.API.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;
    private readonly IDepartmentRepository _departmentRepository;

    public EmployeeService(
    IEmployeeRepository repository,
    IDepartmentRepository departmentRepository)
    {
        _repository = repository;
        _departmentRepository = departmentRepository;
    }

    public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
    {
        if (await _departmentRepository.GetByIdAsync(dto.DepartmentId) == null)
        {
            throw new InvalidOperationException("Department does not exist.");
        }
        if (await _repository.EmailExistsAsync(dto.Email))
            throw new InvalidOperationException("Email already exists.");

        if (await _repository.EmployeeCodeExistsAsync(dto.EmployeeCode))
            throw new InvalidOperationException("Employee code already exists.");

        var employee = new Employee
        {
            EmployeeCode = dto.EmployeeCode,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            DepartmentId = dto.DepartmentId,
            Designation = dto.Designation,
            Salary = dto.Salary,
            JoiningDate = dto.JoiningDate!.Value,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(employee);
        await _repository.SaveChangesAsync();

        var savedEmployee = await _repository.GetByIdAsync(employee.Id);

        return MapToResponse(savedEmployee!);
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);

        return employee == null ? null : MapToResponse(employee);
    }

    public async Task<List<EmployeeResponseDto>> GetAllAsync()
    {
        var employees = await _repository.GetAllAsync();

        return employees.Select(MapToResponse).ToList();
    }

    public async Task<EmployeeResponseDto?> UpdateAsync(
        int id, UpdateEmployeeDto dto)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return null;
        if (await _departmentRepository.GetByIdAsync(dto.DepartmentId) == null)
        {
            throw new InvalidOperationException("Department does not exist.");
        }
        if (await _repository.EmailExistsAsync(dto.Email) &&
            !string.Equals(employee.Email, dto.Email,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Email already exists.");
        }

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.Phone = dto.Phone;
        employee.DepartmentId = dto.DepartmentId;
        employee.Designation = dto.Designation;
        employee.Salary = dto.Salary;
        employee.JoiningDate = dto.JoiningDate;
        if (dto.IsActive.HasValue)
        {
            employee.IsActive = dto.IsActive.Value;
        }
        employee.UpdatedAt = DateTime.UtcNow;

        _repository.Update(employee);
        await _repository.SaveChangesAsync();

        var updatedEmployee = await _repository.GetByIdAsync(id);

        return MapToResponse(updatedEmployee!);
    }

    public async Task<PagedResponseDto<EmployeeResponseDto>> SearchAsync(
     EmployeeQueryDto query)
    {
        var employees = _repository.GetQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            employees = employees.Where(e =>
                e.FirstName.Contains(search) ||
                e.LastName.Contains(search) ||
                e.Email.Contains(search) ||
                e.EmployeeCode.Contains(search));
        }

        if (query.DepartmentId.HasValue)
        {
            employees = employees.Where(e =>
                e.DepartmentId == query.DepartmentId.Value);
        }

        if (query.IsActive.HasValue)
        {
            employees = employees.Where(e =>
                e.IsActive == query.IsActive.Value);
        }

        var totalRecords = await employees.CountAsync();

        employees = query.SortBy.ToLower() switch
        {
            "lastname" => query.SortDescending
                ? employees.OrderByDescending(e => e.LastName)
                : employees.OrderBy(e => e.LastName),

            "salary" => query.SortDescending
                ? employees.OrderByDescending(e => e.Salary)
                : employees.OrderBy(e => e.Salary),

            "joiningdate" => query.SortDescending
                ? employees.OrderByDescending(e => e.JoiningDate)
                : employees.OrderBy(e => e.JoiningDate),

            _ => query.SortDescending
                ? employees.OrderByDescending(e => e.FirstName)
                : employees.OrderBy(e => e.FirstName)
        };

        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var items = await employees
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department.Name,
                Designation = e.Designation,
                Salary = e.Salary,
                JoiningDate = e.JoiningDate,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            })
            .ToListAsync();

        return new PagedResponseDto<EmployeeResponseDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
        };
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return false;

        _repository.Delete(employee);
        await _repository.SaveChangesAsync();

        return true;
    }

    private static EmployeeResponseDto MapToResponse(Employee employee)
    {
        return new EmployeeResponseDto
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            DepartmentId = employee.DepartmentId,
            DepartmentName = employee.Department.Name,
            Designation = employee.Designation,
            Salary = employee.Salary,
            JoiningDate = employee.JoiningDate,
            IsActive = employee.IsActive,
            CreatedAt = employee.CreatedAt,
            UpdatedAt = employee.UpdatedAt
        };
    }
}
