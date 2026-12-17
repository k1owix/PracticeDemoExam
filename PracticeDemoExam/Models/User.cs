using PracticeDemoExam.Models;

namespace ChudoObuv.Models;

public class User
{
    public int UserId { get; init; }
    public string Login { get; init; } = "";
    public PersonName Name { get; init; } = new("", "", null);
    public UserRole Role { get; init; }
}
