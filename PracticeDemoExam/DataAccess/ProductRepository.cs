using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv.DataAccess;

public class ProductRepository
{
    private readonly Database database;

    public ProductRepository(Database database)
    {
        this.database = database;
    }

    public List<Product> GetAll()
    {
        using AppDbContext context = database.CreateContext();
        List<ProductEntity> entities = context.Products
            .AsNoTracking()
            .Include(p => p.Subcategory)
            .ThenInclude(s => s.Category)
            .Include(p => p.Manufacturer)
            .Include(p => p.Sizes)
            .OrderBy(p => p.Name)
            .ToList();
        return entities.Select(ToModel).ToList();
    }

    public List<Category> GetCategories()
    {
        using AppDbContext context = database.CreateContext();
        return context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new Category { CategoryId = c.CategoryId, Name = c.Name })
            .ToList();
    }

    private static Product ToModel(ProductEntity entity)
    {
        var product = new Product
        {
            ProductId = entity.ProductId,
            Name = entity.Name,
            CategoryId = entity.Subcategory.CategoryId,
            CategoryName = entity.Subcategory.Category.Name,
            SubcategoryName = entity.Subcategory.Name,
            ManufacturerName = entity.Manufacturer.Name,
            ImageFileName = entity.ImageFileName,
            Composition = entity.Composition,
            Description = entity.Description,
            Price = entity.Price,
            FinalPrice = entity.Price
        };
        product.Sizes.AddRange(entity.Sizes
            .OrderBy(s => s.Size)
            .Select(s => new ProductSize { ProductSizeId = s.ProductSizeId, Size = s.Size, Quantity = s.Quantity }));
        return product;
    }
}
