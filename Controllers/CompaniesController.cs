
using DapperCRUD.Models;
using DapperCRUD.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Dapper_CRUD.Controllers;

[ApiController]
[Route("api/companies")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyRepository _repository;

    public CompaniesController(ICompanyRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var companies = await _repository.GetAllAsync();
        return Ok(companies);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var company = await _repository.GetByIdAsync(id);

        if (company == null)
        {
            return NotFound("Company not found");
        }

        return Ok(company);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Company company)
    {
        var id = await _repository.CreateAsync(company);
        company.Id = id;

        return CreatedAtAction(nameof(GetById), new { id = id }, company);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Company company)
    {
        company.Id = id;
        var updated = await _repository.UpdateAsync(company);

        if (!updated)
        {
            return NotFound("Company not found");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound("Company not found");
        }

        return NoContent();
    }
}
