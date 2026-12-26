using EmployeeManagementSystem.API.Models;

namespace EmployeeManagementSystem.API.Interfaces;

public interface IDepartmentRepository
{
    Task<List<Department>> GetAllAsync();

    Task<Department?> GetByIdAsync(int id);

    Task<bool> NameExistsAsync(string name);

    Task AddAsync(Department department);

    void Delete(Department department);

    Task SaveChangesAsync();
}