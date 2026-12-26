
using EmployeeManagementSystem.API.DTOs;

namespace EmployeeManagementSystem.API.Interfaces;

public interface IEmployeeService
{
    Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);

    Task<EmployeeResponseDto?> GetByIdAsync(int id);

    Task<List<EmployeeResponseDto>> GetAllAsync();

    Task<EmployeeResponseDto?> UpdateAsync(int id, UpdateEmployeeDto dto);

    Task<bool> DeleteAsync(int id);
    Task<PagedResponseDto<EmployeeResponseDto>> SearchAsync(EmployeeQueryDto query);
}
