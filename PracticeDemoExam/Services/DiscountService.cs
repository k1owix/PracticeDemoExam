using ChudoObuv.DataAccess;
using ChudoObuv.Models;

namespace ChudoObuv.Services;

public class DiscountService
{
    private const decimal DiscountRate = 0.25m;

    private readonly OrderRepository orderRepository;

    public DiscountService(OrderRepository orderRepository)
    {
        this.orderRepository = orderRepository;
    }

    public void Apply(IEnumerable<Product> products, DateTime calculationDate)
    {
        var currentMonth = new DateTime(calculationDate.Year, calculationDate.Month, 1);
        HashSet<int> orderedIds = orderRepository.GetOrderedProductIds(currentMonth.AddMonths(-1), currentMonth);
        foreach (Product product in products)
        {
            product.HasDiscount = !orderedIds.Contains(product.ProductId);
            product.FinalPrice = product.HasDiscount
                ? Math.Round(product.Price * (1 - DiscountRate), 2, MidpointRounding.AwayFromZero)
                : product.Price;
        }
    }
}
