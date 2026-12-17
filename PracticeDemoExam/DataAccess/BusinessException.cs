namespace ChudoObuv.DataAccess;

// Ошибка с текстом, который можно показать пользователю
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message)
    {
    }
}
