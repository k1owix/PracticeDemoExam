using ChudoObuv.DataAccess;
using Microsoft.Data.SqlClient;

namespace ChudoObuv.Forms;

public static class Messages
{
    public static void Info(string text)
    {
        MessageBox.Show(text, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void Warning(string text)
    {
        MessageBox.Show(text, "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void Error(string text)
    {
        MessageBox.Show(text, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static bool Confirm(string text)
    {
        return MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    public static void ShowException(Exception exception)
    {
        switch (exception)
        {
            case BusinessException:
                Warning(exception.Message);
                break;
            case not null when exception.GetBaseException() is SqlException:
                Error($"Ошибка базы данных.\n\nПодробности: {exception.GetBaseException().Message}");
                break;
            default:
                Error($"Непредвиденная ошибка. Повторите действие или перезапустите приложение.\n\nПодробности: {exception.Message}");
                break;
        }
    }

    public static void Run(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            ShowException(exception);
        }
    }
}
