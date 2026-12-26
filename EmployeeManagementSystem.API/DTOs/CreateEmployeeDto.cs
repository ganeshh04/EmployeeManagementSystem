
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.API.DTOs;

public class CreateEmployeeDto
{
    [Required(ErrorMessage = "Employee code is required.")]
    [StringLength(20, MinimumLength = 3)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Enter a valid phone number.")]
    [StringLength(15)]
    public string? Phone { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a valid department.")]
    public int DepartmentId { get; set; }

    [Required(ErrorMessage = "Designation is required.")]
    [StringLength(100)]
    public string Designation { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999",
        ErrorMessage = "Salary must be greater than zero.")]
    public decimal Salary { get; set; }

    [Required]
    public DateTime? JoiningDate { get; set; }
}
