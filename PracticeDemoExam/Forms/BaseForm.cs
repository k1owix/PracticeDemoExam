namespace ChudoObuv.Forms;

public class BaseForm : Form
{
    private readonly Label userLabel = new() { AutoSize = true, Anchor = AnchorStyles.Right };

    protected BaseForm(string title, string? backText = "Назад")
    {
        Text = $"Чудо Обувь — {title}";
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = Theme.CreateFont(11);
        BackColor = Theme.Background;
        StartPosition = FormStartPosition.CenterScreen;
        if (File.Exists(ImageStore.GetPath("icon.ico")))
        {
            Icon = new Icon(ImageStore.GetPath("icon.ico"));
        }

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 60,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(10, 0, 10, 0),
            BackColor = Theme.Secondary
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        if (backText is not null)
        {
            Button backButton = Theme.CreateButton(backText);
            backButton.Anchor = AnchorStyles.Left;
            backButton.Click += (_, _) => Close();
            header.Controls.Add(backButton, 0, 0);
        }
        header.Controls.Add(new Label { Text = title, AutoSize = true, Anchor = AnchorStyles.Left, Font = Theme.CreateFont(18, FontStyle.Bold) }, 1, 0);
        header.Controls.Add(userLabel, 2, 0);

        // Порядок добавления важен: заголовок должен пристыковаться раньше содержимого
        Controls.Add(Content);
        Controls.Add(header);
    }

    protected Panel Content { get; } = new() { Dock = DockStyle.Fill, Padding = new Padding(10) };

    protected void ShowUser(string fullName)
    {
        userLabel.Text = fullName;
    }
}
