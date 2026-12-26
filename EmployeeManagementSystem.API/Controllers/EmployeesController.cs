using EmployeeManagementSystem.API.DTOs;
using EmployeeManagementSystem.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeesController(IEmployeeService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDto dto)
    {
        try
        {
            var employee = await _service.CreateAsync(dto);
            return CreatedAtAction(
                nameof(GetById),
                new { id = employee.Id },
                employee
            );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _service.GetByIdAsync(id);

        if (employee == null)
            return NotFound(new { message = "Employee not found." });

        return Ok(employee);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new EmployeeQueryDto
        {
            PageNumber = 1,
            PageSize = 10
        };

        var result = await _service.SearchAsync(query);
        return Ok(result);
    }
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] EmployeeQueryDto query)
    {
        var result = await _service.SearchAsync(query);
        return Ok(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateEmployeeDto dto)
    {
        try
        {
            var employee = await _service.UpdateAsync(id, dto);

            if (employee == null)
                return NotFound(new { message = "Employee not found." });

            return Ok(employee);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Employee not found." });

        return NoContent();
    }
}