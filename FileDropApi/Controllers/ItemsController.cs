using FileDropApi.Data;
using FileDropApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FileDropApi.Controllers;

[ApiController]
[Route("items")]
public class ItemsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ItemsController(AppDbContext db) => _db = db;

    // GET /items
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Item>>> GetAll([FromQuery] string? q)
    {
        var query = _db.Items.AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(i => i.Name.Contains(q));

        var list = await query
            .OrderBy(i => i.Name)
            .ToListAsync();

        return Ok(list);
    }

    // GET /items/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Item>> GetById(int id)
    {
        var item = await _db.Items.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    // POST /items
    [HttpPost]
    public async Task<ActionResult<Item>> Create([FromBody] CreateItemDto dto)
    {
        if (dto is null) return BadRequest("Body requerido.");

        var name = (dto.Name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name)) return BadRequest("Name es requerido.");
        if (dto.Price < 0) return BadRequest("Price debe ser >= 0.");
        if (dto.Stock < 0) return BadRequest("Stock debe ser >= 0.");

        var item = new Item
        {
            Name = name,
            Price = dto.Price,
            Stock = dto.Stock
        };

        _db.Items.Add(item);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    // PUT /items/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Item>> Update(int id, [FromBody] UpdateItemDto dto)
    {
        var item = await _db.Items.FindAsync(id);
        if (item is null) return NotFound();

        if (dto.Name is not null)
        {
            var name = dto.Name.Trim();
            if (string.IsNullOrWhiteSpace(name)) return BadRequest("Name no puede quedar vacío.");
            item.Name = name;
        }

        if (dto.Price is not null)
        {
            if (dto.Price < 0) return BadRequest("Price debe ser >= 0.");
            item.Price = dto.Price.Value;
        }

        if (dto.Stock is not null)
        {
            if (dto.Stock < 0) return BadRequest("Stock debe ser >= 0.");
            item.Stock = dto.Stock.Value;
        }

        await _db.SaveChangesAsync();
        return Ok(item);
    }

    // DELETE /items/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item is null) return NotFound();

        _db.Items.Remove(item);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}

/* ===== DTOs ===== */

public record CreateItemDto(string Name, decimal Price, int Stock);

// Para PUT se permiten cambios parciales
public class UpdateItemDto
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
}
