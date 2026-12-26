using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.API.DTOs;

public class CreateDepartmentDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Description { get; set; }
}