namespace ChudoObuv.Models;

public class ProductSize
{
    public int ProductSizeId { get; init; }
    public decimal Size { get; init; }
    public int Quantity { get; init; }

    public override string ToString()
    {
        return Size.ToString("0.#");
    }
}
