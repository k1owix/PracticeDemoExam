namespace ChudoObuv.Models;

public class Order
{
    public int OrderId { get; init; }
    public DateTime OrderDate { get; init; }
    public string CustomerFullName { get; init; } = "";
    public decimal Total { get; init; }
}
