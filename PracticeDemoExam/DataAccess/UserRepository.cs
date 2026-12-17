using ChudoObuv.Models;
using PracticeDemoExam.Models;

namespace ChudoObuv.DataAccess;

public class UserRepository
{
    private readonly Database database;

    public UserRepository(Database database)
    {
        this.database = database;
    }

    public User? GetByLogin(string login)
    {
        using AppDbContext context = database.CreateContext();
        UserEntity? user = context.Users.FirstOrDefault(u => u.Login == login);
        if (user is null)
        {
            return null;
        }
        return new User
        {
            UserId = user.UserId,
            Login = user.Login,
            Name = new PersonName(user.LastName, user.FirstName, user.MiddleName),
            Role = (UserRole)user.RoleId
        };
    }
}
