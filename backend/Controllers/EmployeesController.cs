using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeStore _store;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(IEmployeeStore store, ILogger<EmployeesController> logger)
    {
        _store = store;
        _logger = logger;
    }

    // GET: api/employees
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? department, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0 || pageSize > 100) pageSize = 10;

        var (items, total) = await _store.GetAllAsync(search, department, page, pageSize);
        return Ok(new { total, page, pageSize, items });
    }

    // GET: api/employees/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var emp = await _store.GetByIdAsync(id);
        if (emp == null) return NotFound(new { message = $"Employee with id {id} not found." });
        return Ok(emp);
    }

    // POST: api/employees
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Employee employee)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var created = await _store.CreateAsync(employee);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating employee");
            return StatusCode(500, new { message = "An error occurred while creating the employee." });
        }
    }

    // PUT: api/employees/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Employee updated)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != updated.Id) return BadRequest(new { message = "ID mismatch." });

        try
        {
            var ok = await _store.UpdateAsync(id, updated);
            if (!ok) return NotFound(new { message = $"Employee with id {id} not found." });
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating employee {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the employee." });
        }
    }

    // DELETE: api/employees/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _store.DeleteAsync(id);
        if (!ok) return NotFound(new { message = $"Employee with id {id} not found." });
        return NoContent();
    }
}
