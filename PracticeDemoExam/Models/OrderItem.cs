namespace ChudoObuv.Models;

public class OrderItem
{
    public int OrderItemId { get; init; }
    public int ProductId { get; init; }
    public int ProductSizeId { get; init; }
    public string ProductName { get; init; } = "";
    public string ManufacturerName { get; init; } = "";
    public decimal Size { get; init; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal LineTotal => Quantity * UnitPrice;
}
