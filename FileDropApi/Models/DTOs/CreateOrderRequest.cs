namespace FileDropApi.Dtos;

public class CreateOrderDetailDto
{
    public int ItemId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class CreateOrderRequest
{
    public int PersonId { get; set; }
    public List<CreateOrderDetailDto> Details { get; set; } = new();
}
