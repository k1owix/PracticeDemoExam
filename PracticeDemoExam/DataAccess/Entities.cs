namespace ChudoObuv.DataAccess;

public class UserEntity
{
    public int UserId { get; set; }
    public string Login { get; set; } = "";
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string? MiddleName { get; set; }
    public int RoleId { get; set; }
}

public class CategoryEntity
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = "";
}

public class SubcategoryEntity
{
    public int SubcategoryId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = "";
    public CategoryEntity Category { get; set; } = null!;
}

public class ManufacturerEntity
{
    public int ManufacturerId { get; set; }
    public string Name { get; set; } = "";
}

public class ProductEntity
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public int SubcategoryId { get; set; }
    public int ManufacturerId { get; set; }
    public string? ImageFileName { get; set; }
    public string Composition { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public SubcategoryEntity Subcategory { get; set; } = null!;
    public ManufacturerEntity Manufacturer { get; set; } = null!;
    public List<ProductSizeEntity> Sizes { get; set; } = new();
}

public class ProductSizeEntity
{
    public int ProductSizeId { get; set; }
    public int ProductId { get; set; }
    public decimal Size { get; set; }
    public int Quantity { get; set; }
    public ProductEntity Product { get; set; } = null!;
}

public class OrderEntity
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public string CustomerLastName { get; set; } = "";
    public string CustomerFirstName { get; set; } = "";
    public string? CustomerMiddleName { get; set; }
    public int CreatedByUserId { get; set; }
    public List<OrderItemEntity> Items { get; set; } = new();
}

public class OrderItemEntity
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int ProductSizeId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public OrderEntity Order { get; set; } = null!;
    public ProductSizeEntity ProductSize { get; set; } = null!;
}
