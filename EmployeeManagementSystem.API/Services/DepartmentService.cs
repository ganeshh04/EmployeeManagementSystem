using EmployeeManagementSystem.API.DTOs;
using EmployeeManagementSystem.API.Interfaces;
using EmployeeManagementSystem.API.Models;

namespace EmployeeManagementSystem.API.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repository;

    public DepartmentService(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<DepartmentResponseDto>> GetAllAsync()
    {
        var departments = await _repository.GetAllAsync();

        return departments.Select(MapToResponse).ToList();
    }

    public async Task<DepartmentResponseDto?> GetByIdAsync(int id)
    {
        var department = await _repository.GetByIdAsync(id);

        return department == null ? null : MapToResponse(department);
    }

    public async Task<DepartmentResponseDto> CreateAsync(
        CreateDepartmentDto dto)
    {
        if (await _repository.NameExistsAsync(dto.Name))
            throw new InvalidOperationException("Department already exists.");

        var department = new Department
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(department);
        await _repository.SaveChangesAsync();

        return MapToResponse(department);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var department = await _repository.GetByIdAsync(id);

        if (department == null)
            return false;

        if (department.Employees.Any())
            throw new InvalidOperationException(
                "Cannot delete a department that has employees.");

        _repository.Delete(department);
        await _repository.SaveChangesAsync();

        return true;
    }

    private static DepartmentResponseDto MapToResponse(
        Department department)
    {
        return new DepartmentResponseDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            IsActive = department.IsActive,
            EmployeeCount = department.Employees.Count(e => !e.IsDeleted)
        };
    }
}