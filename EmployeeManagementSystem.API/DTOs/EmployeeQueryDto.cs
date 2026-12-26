namespace EmployeeManagementSystem.API.DTOs;

public class EmployeeQueryDto
{
    public string? Search { get; set; }

    public int? DepartmentId { get; set; }

    public bool? IsActive { get; set; }

    public string SortBy { get; set; } = "FirstName";

    public bool SortDescending { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}