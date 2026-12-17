using ChudoObuv.Models;

namespace ChudoObuv.Services;

public class Session
{
    public User? CurrentUser { get; private set; }

    public UserRole Role => CurrentUser?.Role ?? UserRole.Guest;
    public string FullName => CurrentUser?.Name.FullName ?? "Гость";
    public bool CanSearch => Role >= UserRole.User;
    public bool CanOrder => Role >= UserRole.User;
    public bool CanManageOrders => Role >= UserRole.Manager;
    public bool CanEnterCustomer => Role >= UserRole.Manager;
    public bool CanEditOrders => Role == UserRole.Admin;

    public void SignIn(User user)
    {
        CurrentUser = user;
    }

    public void SignOut()
    {
        CurrentUser = null;
    }
}
