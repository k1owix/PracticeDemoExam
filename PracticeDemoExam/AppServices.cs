using ChudoObuv.DataAccess;
using ChudoObuv.Services;

namespace ChudoObuv;

public class AppServices
{
    public AppServices()
    {
        var database = new Database();
        Products = new ProductRepository(database);
        Orders = new OrderRepository(database);
        Session = new Session();
        Auth = new AuthService(new UserRepository(database));
        Discount = new DiscountService(Orders);
        Cart = new CartService(Orders, Session);
    }

    public ProductRepository Products { get; }
    public OrderRepository Orders { get; }
    public Session Session { get; }
    public AuthService Auth { get; }
    public DiscountService Discount { get; }
    public CartService Cart { get; }
}
