using ChudoObuv.Models;

namespace ChudoObuv.Forms;

public class LoginForm : BaseForm
{
    private readonly AppServices services;
    private readonly TextBox loginBox = new() { Width = 300, MaxLength = 50, PlaceholderText = "Логин" };

    public LoginForm(AppServices services) : base("Вход", null)
    {
        this.services = services;
        ClientSize = new Size(520, 460);
        MinimumSize = Size;

        var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(90, 10, 0, 0) };
        var logo = new PictureBox { Size = new Size(300, 180), SizeMode = PictureBoxSizeMode.Zoom, Image = ImageStore.Load("logo.png") };
        Button loginButton = Theme.CreateButton("Войти", true);
        Button guestButton = Theme.CreateButton("Продолжить без входа");
        loginButton.Click += (_, _) => Messages.Run(SignIn);
        guestButton.Click += (_, _) => OpenCatalog();
        layout.Controls.AddRange(new Control[] { logo, new Label { Text = "Введите логин:", AutoSize = true }, loginBox, loginButton, guestButton });
        Content.Controls.Add(layout);
        AcceptButton = loginButton;
    }

    private void SignIn()
    {
        User user = services.Auth.Login(loginBox.Text);
        services.Session.SignIn(user);
        OpenCatalog();
    }

    private void OpenCatalog()
    {
        Hide();
        using (var catalog = new CatalogForm(services))
        {
            catalog.ShowDialog();
        }
        services.Session.SignOut();
        services.Cart.Clear();
        loginBox.Clear();
        Show();
    }
}
