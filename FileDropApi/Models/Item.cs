using System.ComponentModel.DataAnnotations;

namespace FileDropApi.Models;

public class Item
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    // Inventario
    [Range(0, int.MaxValue)]
    public int Stock { get; set; } = 0;

    // << NUEVO: estado para el filtro global o mapeo >>
    public bool IsActive { get; set; } = true;

    // << NUEVO: navegación usada por OnModelCreating >>
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
