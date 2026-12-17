using ChudoObuv.Forms;

namespace ChudoObuv;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Messages.ShowException(e.Exception);
        try
        {
            var services = new AppServices();
            Application.Run(new LoginForm(services));
        }
        catch (Exception exception)
        {
            Messages.ShowException(exception);
        }
    }
}
