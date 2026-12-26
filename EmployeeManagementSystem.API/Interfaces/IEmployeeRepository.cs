using EmployeeManagementSystem.API.Models;

namespace EmployeeManagementSystem.API.Interfaces;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id);

    Task<List<Employee>> GetAllAsync();

    Task<bool> ExistsAsync(int id);

    Task<bool> EmailExistsAsync(string email);

    Task<bool> EmployeeCodeExistsAsync(string employeeCode);
    IQueryable<Employee> GetQueryable();

    Task AddAsync(Employee employee);

    void Update(Employee employee);

    void Delete(Employee employee);

    Task SaveChangesAsync();
}


