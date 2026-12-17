using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PracticeDemoExam.Models;

namespace ChudoObuv.DataAccess;

public class OrderRepository
{
    private readonly Database database;

    public OrderRepository(Database database)
    {
        this.database = database;
    }

    public HashSet<int> GetOrderedProductIds(DateTime from, DateTime to)
    {
        using AppDbContext context = database.CreateContext();
        return context.OrderItems
            .Where(i => i.Order.OrderDate >= from && i.Order.OrderDate < to)
            .Select(i => i.ProductSize.ProductId)
            .Distinct()
            .ToHashSet();
    }

    public List<Order> GetAll()
    {
        using AppDbContext context = database.CreateContext();
        var rows = context.Orders
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.OrderId)
            .Select(o => new
            {
                o.OrderId,
                o.OrderDate,
                o.CustomerLastName,
                o.CustomerFirstName,
                o.CustomerMiddleName,
                Total = o.Items.Sum(i => i.Quantity * i.UnitPrice)
            })
            .ToList();
        return rows
            .Select(r => new Order
            {
                OrderId = r.OrderId,
                OrderDate = r.OrderDate,
                CustomerFullName = new PersonName(r.CustomerLastName, r.CustomerFirstName, r.CustomerMiddleName).FullName,
                Total = r.Total
            })
            .ToList();
    }

    public List<OrderItem> GetItems(int orderId)
    {
        using AppDbContext context = database.CreateContext();
        return context.OrderItems
            .Where(i => i.OrderId == orderId)
            .OrderBy(i => i.OrderItemId)
            .Select(i => new OrderItem
            {
                OrderItemId = i.OrderItemId,
                ProductId = i.ProductSize.ProductId,
                ProductSizeId = i.ProductSizeId,
                ProductName = i.ProductSize.Product.Name,
                ManufacturerName = i.ProductSize.Product.Manufacturer.Name,
                Size = i.ProductSize.Size,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            })
            .ToList();
    }

    public int Create(DateTime orderDate, PersonName customer, int userId, IReadOnlyCollection<OrderItem> items)
    {
        if (items.Count == 0)
        {
            throw new BusinessException("Заказ пуст. Добавьте хотя бы один товар.");
        }
        using AppDbContext context = database.CreateContext();
        using IDbContextTransaction transaction = context.Database.BeginTransaction();
        var order = new OrderEntity
        {
            OrderDate = orderDate,
            CustomerLastName = customer.LastName,
            CustomerFirstName = customer.FirstName,
            CustomerMiddleName = customer.MiddleName,
            CreatedByUserId = userId
        };
        
        foreach (OrderItem item in items.OrderBy(i => i.ProductSizeId))
        {
            int updated = context.ProductSizes
                .Where(s => s.ProductSizeId == item.ProductSizeId && s.Quantity >= item.Quantity)
                .ExecuteUpdate(u => u.SetProperty(s => s.Quantity, s => s.Quantity - item.Quantity));
            if (updated == 0)
            {
                throw new BusinessException($"Недостаточно товара «{item.ProductName}», размер {item.Size:0.#}. Обновите каталог.");
            }
            order.Items.Add(new OrderItemEntity
            {
                ProductSizeId = item.ProductSizeId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }
        context.Orders.Add(order);
        context.SaveChanges();
        transaction.Commit();
        return order.OrderId;
    }

    public void Delete(int orderId)
    {
        using AppDbContext context = database.CreateContext();
        using IDbContextTransaction transaction = context.Database.BeginTransaction();
        LockOrder(context, orderId);
        List<OrderItemEntity> items = context.OrderItems.AsNoTracking().Where(i => i.OrderId == orderId).ToList();
        foreach (OrderItemEntity item in items)
        {
            ReturnToStock(context, item);
        }
        
        context.Orders.Where(o => o.OrderId == orderId).ExecuteDelete();
        transaction.Commit();
    }

    public void DeleteItem(int orderId, int orderItemId)
    {
        using AppDbContext context = database.CreateContext();
        using IDbContextTransaction transaction = context.Database.BeginTransaction();
        LockOrder(context, orderId);
        List<OrderItemEntity> items = context.OrderItems.AsNoTracking().Where(i => i.OrderId == orderId).ToList();
        if (items.Count <= 1)
        {
            throw new BusinessException("Нельзя удалить последнюю позицию. Удалите заказ целиком.");
        }
        OrderItemEntity item = items.FirstOrDefault(i => i.OrderItemId == orderItemId)
            ?? throw new BusinessException("Позиция не найдена. Обновите состав заказа.");
        ReturnToStock(context, item);
        context.OrderItems.Where(i => i.OrderItemId == orderItemId).ExecuteDelete();
        transaction.Commit();
    }

    public void UpdateDate(int orderId, DateTime orderDate)
    {
        using AppDbContext context = database.CreateContext();
        int updated = context.Orders
            .Where(o => o.OrderId == orderId)
            .ExecuteUpdate(u => u.SetProperty(o => o.OrderDate, orderDate.Date));
        if (updated == 0)
        {
            throw new BusinessException("Заказ не найден. Возможно, он уже удалён.");
        }
    }

    private static void ReturnToStock(AppDbContext context, OrderItemEntity item)
    {
        context.ProductSizes
            .Where(s => s.ProductSizeId == item.ProductSizeId)
            .ExecuteUpdate(u => u.SetProperty(s => s.Quantity, s => s.Quantity + item.Quantity));
    }

    private static void LockOrder(AppDbContext context, int orderId)
    {
        List<int> found = context.Database
            .SqlQuery<int>($"SELECT OrderId AS Value FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderId = {orderId}")
            .ToList();
        if (found.Count == 0)
        {
            throw new BusinessException("Заказ не найден. Возможно, он уже удалён.");
        }
    }
}
