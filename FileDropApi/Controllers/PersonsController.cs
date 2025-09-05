using FileDropApi.Data;
using FileDropApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FileDropApi.Controllers;

[ApiController]
[Route("persons")]
public class PersonsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PersonsController(AppDbContext db) => _db = db;

    // GET /persons  (ya lo tenías)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Person>>> GetAll([FromQuery] string? q = null)
    {
        var query = _db.Persons.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p => p.FullName.Contains(q));
        var list = await query.OrderBy(p => p.FullName).ToListAsync();
        return Ok(list);
    }

    // GET /persons/{id}  (útil para CreatedAtAction)
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Person>> GetById(int id)
    {
        var person = await _db.Persons.FindAsync(id);
        return person is null ? NotFound() : Ok(person);
    }

    // POST /persons  <<< NUEVO
    [HttpPost]
    public async Task<ActionResult<Person>> Create([FromBody] CreatePersonDto dto)
    {
        if (dto is null || string.IsNullOrWhiteSpace(dto.FullName))
            return BadRequest("FullName es requerido.");

        var person = new Person
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email?.Trim()
        };

        _db.Persons.Add(person);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = person.Id }, person);
    }
}

// DTO sencillo para alta
public record CreatePersonDto(string FullName, string? Email);
