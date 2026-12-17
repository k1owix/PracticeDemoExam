using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ChudoObuv.DataAccess;

public class Database
{
    private readonly DbContextOptions<AppDbContext> options;

    public Database()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();
        string connectionString = configuration.GetConnectionString("ChudoObuv")
            ?? throw new BusinessException("В appsettings.json не задана строка подключения ChudoObuv.");
        options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString)
            .Options;
    }

    public AppDbContext CreateContext()
    {
        return new AppDbContext(options);
    }
}
