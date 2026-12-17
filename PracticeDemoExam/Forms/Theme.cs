namespace ChudoObuv.Forms;

public static class Theme
{
    public static readonly Color Background = ColorTranslator.FromHtml("#FFFFFF");
    public static readonly Color Secondary = ColorTranslator.FromHtml("#D2F6E7");
    public static readonly Color Accent = ColorTranslator.FromHtml("#70B2AF");
    public static readonly Color LowStock = ColorTranslator.FromHtml("#FF8080");

    public static Font CreateFont(float size, FontStyle style = FontStyle.Regular)
    {
        return new Font("Calibri", size, style);
    }

    public static DataGridView CreateGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            BackgroundColor = Background,
            EnableHeadersVisualStyles = false
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Secondary;
        grid.DefaultCellStyle.SelectionBackColor = Accent;
        grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        return grid;
    }

    public static Button CreateButton(string text, bool isAccent = false)
    {
        return new Button
        {
            Text = text,
            AutoSize = true,
            Padding = new Padding(10, 3, 10, 3),
            FlatStyle = FlatStyle.Flat,
            BackColor = isAccent ? Accent : Background,
            Cursor = Cursors.Hand
        };
    }
}
