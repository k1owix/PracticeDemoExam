using Microsoft.EntityFrameworkCore;

namespace ChudoObuv.DataAccess;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<ProductSizeEntity> ProductSizes => Set<ProductSizeEntity>();
    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserEntity>().ToTable("Users").HasKey(e => e.UserId);
        modelBuilder.Entity<CategoryEntity>().ToTable("Categories").HasKey(e => e.CategoryId);
        modelBuilder.Entity<SubcategoryEntity>().ToTable("Subcategories").HasKey(e => e.SubcategoryId);
        modelBuilder.Entity<ManufacturerEntity>().ToTable("Manufacturers").HasKey(e => e.ManufacturerId);
        modelBuilder.Entity<ProductEntity>().ToTable("Products").HasKey(e => e.ProductId);
        modelBuilder.Entity<ProductSizeEntity>().ToTable("ProductSizes").HasKey(e => e.ProductSizeId);
        modelBuilder.Entity<OrderEntity>().ToTable("Orders").HasKey(e => e.OrderId);
        modelBuilder.Entity<OrderItemEntity>().ToTable("OrderItems").HasKey(e => e.OrderItemId);

        modelBuilder.Entity<ProductEntity>().Property(e => e.Price).HasPrecision(10, 2);
        modelBuilder.Entity<ProductSizeEntity>().Property(e => e.Size).HasPrecision(4, 1);
        modelBuilder.Entity<OrderItemEntity>().Property(e => e.UnitPrice).HasPrecision(10, 2);
        modelBuilder.Entity<OrderEntity>().Property(e => e.OrderDate).HasColumnType("date");
    }
}
