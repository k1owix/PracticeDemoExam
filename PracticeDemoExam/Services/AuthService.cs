using ChudoObuv.DataAccess;
using ChudoObuv.Models;
using ChudoObuv.Validators;

namespace ChudoObuv.Services;

public class AuthService
{
    private readonly UserRepository userRepository;

    public AuthService(UserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    public User Login(string login)
    {
        string? error = InputValidator.ValidateLogin(login);
        if (error is not null)
        {
            throw new BusinessException(error);
        }
        return userRepository.GetByLogin(login.Trim())
            ?? throw new BusinessException("Пользователь с таким логином не найден.");
    }
}
