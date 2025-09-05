using System.Linq;
using FileDropApi.Data;
using FileDropApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FileDropApi.Controllers;

[ApiController]
[Route("orders")] // => /orders
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    public OrdersController(AppDbContext db) => _db = db;

    // GET /orders  -> lista todas las órdenes (con Person y Details->Item)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetAll()
    {
        var orders = await _db.Orders
            .Include(o => o.Person)
            .Include(o => o.Details)
                .ThenInclude(d => d.Item)
            .OrderByDescending(o => o.CreatedAt) // si tu modelo no tiene CreatedAt, quita esta línea
            .AsNoTracking()
            .ToListAsync();

        return Ok(orders);
    }

    // GET /orders/{id} -> una orden por id (con Person y Details->Item)
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Order>> GetById(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Person)
            .Include(o => o.Details)
                .ThenInclude(d => d.Item)
            .FirstOrDefaultAsync(o => o.Id == id);

        return order is null ? NotFound() : Ok(order);
    }

    // POST /orders -> crea una orden, descuenta stock y calcula total (transaccional)
    // Body:
    // {
    //   "personId": 1,
    //   "details": [{ "itemId": 3, "quantity": 5, "unitPrice": 75 }]
    // }
    [HttpPost]
    public async Task<ActionResult<Order>> Create([FromBody] CreateOrderDto dto)
    {
        if (dto is null || dto.Details is null || dto.Details.Count == 0)
            return BadRequest("La orden debe tener al menos un detalle.");

        // Validar persona
        var person = await _db.Persons.FindAsync(dto.PersonId);
        if (person is null)
            return NotFound("Persona no encontrada.");

        // Validar items (trackeados para actualizar stock)
        var itemIds = dto.Details.Select(d => d.ItemId).Distinct().ToList();
        var items = await _db.Items
            .Where(i => itemIds.Contains(i.Id))
            .ToDictionaryAsync(i => i.Id);

        if (items.Count != itemIds.Count)
            return BadRequest("Uno o más ItemId no existen.");

        foreach (var d in dto.Details)
        {
            if (d.Quantity <= 0) return BadRequest("Quantity debe ser > 0.");
            // d.UnitPrice puede venir, pero el servidor usará el precio vigente del Item
        }

        await using var tx = await _db.Database.BeginTransactionAsync();

        var order = new Order
        {
            PersonId = dto.PersonId,
            Details = new List<OrderDetail>()
        };

        decimal total = 0m;

        foreach (var d in dto.Details)
        {
            var item = items[d.ItemId];

            if (item.Stock < d.Quantity)
                return BadRequest($"Stock insuficiente para '{item.Name}'. Disponible: {item.Stock}");

            var unit = item.Price;                // servidor define el precio vigente
            var line = unit * d.Quantity;

            order.Details.Add(new OrderDetail
            {
                ItemId    = item.Id,
                Quantity  = d.Quantity,
                UnitPrice = unit,
                LineTotal = line
            });

            item.Stock -= d.Quantity;             // 👈 DESCUENTO DE STOCK
            total += line;
        }

        order.Total = total;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();             // persiste orden + nuevo stock
        await tx.CommitAsync();

        // Volver a cargar con includes para la respuesta
        await _db.Entry(order).Reference(o => o.Person).LoadAsync();
        await _db.Entry(order).Collection(o => o.Details).LoadAsync();
        foreach (var det in order.Details)
            await _db.Entry(det).Reference(d => d.Item).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }
}

/* ===== DTOs para crear orden ===== */

public class CreateOrderDto
{
    public int PersonId { get; set; }
    public List<CreateOrderDetailDto> Details { get; set; } = new();
}

public class CreateOrderDetailDto
{
    public int ItemId { get; set; }
    public int Quantity { get; set; }

    // Puede venir desde el cliente, pero el servidor usará Item.Price
    public decimal UnitPrice { get; set; }
}
