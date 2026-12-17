using ChudoObuv.DataAccess;
using ChudoObuv.Models;
using ChudoObuv.Validators;
using PracticeDemoExam.Models;

namespace ChudoObuv.Services;

public class CartService
{
    private readonly OrderRepository orderRepository;
    private readonly Session session;
    private readonly List<OrderItem> items = new();
    private readonly Dictionary<int, int> availableQuantities = new();

    public CartService(OrderRepository orderRepository, Session session)
    {
        this.orderRepository = orderRepository;
        this.session = session;
    }

    public IReadOnlyList<OrderItem> Items => items;
    public decimal Total => items.Sum(i => i.LineTotal);

    public void Add(Product product, ProductSize size, int quantity)
    {
        EnsureCanOrder();
        OrderItem? existing = items.FirstOrDefault(i => i.ProductSizeId == size.ProductSizeId);
        int newQuantity = (existing?.Quantity ?? 0) + quantity;
        string? error = InputValidator.ValidateQuantity(quantity, size.Quantity)
            ?? InputValidator.ValidateQuantity(newQuantity, size.Quantity);
        if (error is not null)
        {
            throw new BusinessException(error);
        }
        availableQuantities[size.ProductSizeId] = size.Quantity;
        if (existing is not null)
        {
            existing.Quantity = newQuantity;
            return;
        }
        items.Add(new OrderItem
        {
            ProductId = product.ProductId,
            ProductSizeId = size.ProductSizeId,
            ProductName = product.Name,
            ManufacturerName = product.ManufacturerName,
            Size = size.Size,
            Quantity = quantity,
            UnitPrice = product.FinalPrice
        });
    }

    public void SetQuantity(OrderItem item, int quantity)
    {
        string? error = InputValidator.ValidateQuantity(quantity, availableQuantities[item.ProductSizeId]);
        if (error is not null)
        {
            throw new BusinessException(error);
        }
        item.Quantity = quantity;
    }

    public void Remove(OrderItem item)
    {
        items.Remove(item);
    }

    public void Clear()
    {
        items.Clear();
        availableQuantities.Clear();
    }

    public int Checkout(PersonName customer)
    {
        EnsureCanOrder();
        User user = session.CurrentUser!;
        PersonName name = session.CanEnterCustomer ? customer : user.Name;
        string? error = InputValidator.ValidateCustomer(name);
        if (error is not null)
        {
            throw new BusinessException(error);
        }
        int orderId = orderRepository.Create(DateTime.Today, name, user.UserId, items);
        Clear();
        return orderId;
    }

    private void EnsureCanOrder()
    {
        if (!session.CanOrder)
        {
            throw new BusinessException("Оформление заказа доступно после входа. Вернитесь на форму входа и введите логин.");
        }
    }
}
