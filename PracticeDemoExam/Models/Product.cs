namespace ChudoObuv.Models;

public class Product
{
    public int ProductId { get; init; }
    public string Name { get; init; } = "";
    public int CategoryId { get; init; }
    public string CategoryName { get; init; } = "";
    public string SubcategoryName { get; init; } = "";
    public string ManufacturerName { get; init; } = "";
    public string? ImageFileName { get; init; }
    public string Composition { get; init; } = "";
    public string Description { get; init; } = "";
    public decimal Price { get; init; }
    public bool HasDiscount { get; set; }
    public decimal FinalPrice { get; set; }
    public List<ProductSize> Sizes { get; } = new();

    public int TotalQuantity => Sizes.Sum(s => s.Quantity);
    public string StockLabel => TotalQuantity > 5 ? "много" : "мало";
    public bool IsLowStock => TotalQuantity <= 3;
    public string SizeRange => string.Join(", ", Sizes);
    public string AvailableSizes => string.Join(", ", Sizes.Where(s => s.Quantity > 0).Select(s => $"{s} ({s.Quantity} шт.)"));
}
