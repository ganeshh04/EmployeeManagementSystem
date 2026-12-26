
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.API.DTOs;

public class UpdateEmployeeDto
{
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    [Required]
    public int DepartmentId { get; set; }

    [Required]
    public string Designation { get; set; } = string.Empty;

    [Range(0, 999999999)]
    public decimal Salary { get; set; }

    public DateTime JoiningDate { get; set; }

    public bool? IsActive { get; set; }
}
