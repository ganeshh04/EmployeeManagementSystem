using EmployeeManagementSystem.API.DTOs;

namespace EmployeeManagementSystem.API.Interfaces;

public interface IDepartmentService
{
    Task<List<DepartmentResponseDto>> GetAllAsync();
    Task<DepartmentResponseDto?> GetByIdAsync(int id);
    Task<DepartmentResponseDto> CreateAsync(CreateDepartmentDto dto);
    Task<bool> DeleteAsync(int id);
}