using ChudoObuv.Models;
using PracticeDemoExam.Models;

namespace ChudoObuv.Validators;

public static class InputValidator
{
    private const int MaxNameLength = 50;

    public static string? ValidateLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            return "Введите логин.";
        }
        return login.Trim().Length > MaxNameLength ? "Логин не должен быть длиннее 50 символов." : null;
    }

    public static string? ValidateQuantity(int quantity, int available)
    {
        if (quantity < 1)
        {
            return "Количество должно быть не меньше 1.";
        }
        return quantity > available
            ? $"Доступно только {available} шт. с учётом уже добавленных. Уменьшите количество."
            : null;
    }

    public static bool IsNameChar(char value)
    {
        return char.IsLetter(value) || value is ' ' or '-' or '\'';
    }

    public static string? ValidateCustomer(PersonName name)
    {
        return ValidateNamePart(name.LastName, "Фамилия", true)
            ?? ValidateNamePart(name.FirstName, "Имя", true)
            ?? ValidateNamePart(name.MiddleName, "Отчество", false);
    }

    public static string? ValidateOrderDate(DateTime date)
    {
        if (date.Date > DateTime.Today)
        {
            return "Дата заказа не может быть в будущем. Выберите сегодняшнюю или более раннюю дату.";
        }
        return date.Year < 2000 ? "Дата заказа не может быть раньше 2000 года." : null;
    }

    private static string? ValidateNamePart(string? value, string field, bool required)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return required ? $"Заполните поле «{field}»." : null;
        }
        if (value.Length > MaxNameLength)
        {
            return $"Поле «{field}» не должно быть длиннее {MaxNameLength} символов.";
        }
        return value.All(IsNameChar) ? null : $"В поле «{field}» допустимы только буквы, пробел, дефис и апостроф.";
    }
}
