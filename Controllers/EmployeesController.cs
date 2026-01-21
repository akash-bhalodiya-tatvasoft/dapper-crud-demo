using DapperCRUD.Models;
using DapperCRUD.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Dapper_CRUD.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeRepository _repository;

    public EmployeesController(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _repository.GetAllAsync();
        return Ok(employees);
    }

    [HttpGet("with-company")]
    public async Task<IActionResult> GetWithCompany()
    {
        var employees = await _repository.GetWithCompanyAsync();
        return Ok(employees);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
        {
            return NotFound("Employee not found");
        }

        return Ok(employee);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Employee employee)
    {
        var id = await _repository.CreateAsync(employee);
        employee.Id = id;

        return CreatedAtAction(nameof(GetById), new { id = id }, employee);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Employee employee)
    {
        employee.Id = id;
        var updated = await _repository.UpdateAsync(employee);

        if (!updated)
        {
            return NotFound("Employee not found");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound("Employee not found");
        }

        return NoContent();
    }
}
