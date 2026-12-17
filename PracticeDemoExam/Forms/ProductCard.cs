using ChudoObuv.Models;

namespace ChudoObuv.Forms;

public class ProductCard : Panel
{
    public ProductCard(Product product, Action<Product> open)
    {
        Height = 170;
        Margin = new Padding(0, 0, 0, 8);
        Padding = new Padding(8);
        BorderStyle = BorderStyle.FixedSingle;
        BackColor = product.IsLowStock ? Theme.LowStock : Theme.Background;

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        table.Controls.Add(new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = ImageStore.GetProductImage(product.ImageFileName) }, 0, 0);

        var info = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        info.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        info.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        info.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        info.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        info.Controls.Add(CreateLabel($"{product.ManufacturerName} | {product.Name}", 13, ContentAlignment.TopCenter), 0, 0);
        info.Controls.Add(CreateLabel($"Категория: {product.CategoryName}", 11), 0, 1);
        info.Controls.Add(CreateLabel($"Количество: {product.StockLabel}", 11), 0, 2);
        info.Controls.Add(CreateLabel($"Состав: {product.Composition}", 9), 0, 3);
        table.Controls.Add(info, 1, 0);

        var price = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10, 30, 0, 0) };
        if (product.HasDiscount)
        {
            price.Controls.Add(new Label { Text = $"{product.Price:N2} ₽", AutoSize = true, Font = Theme.CreateFont(11, FontStyle.Strikeout) });
        }
        price.Controls.Add(new Label { Text = $"{product.FinalPrice:N2} ₽", AutoSize = true, Font = Theme.CreateFont(16, FontStyle.Bold) });
        table.Controls.Add(price, 2, 0);

        Controls.Add(table);
        AttachClick(this, () => open(product));
    }

    private static Label CreateLabel(string text, float size, ContentAlignment alignment = ContentAlignment.TopLeft)
    {
        // UseMnemonic выключен, чтобы символ & в данных выводился как есть
        return new Label { Text = text, Dock = DockStyle.Fill, AutoEllipsis = true, TextAlign = alignment, Font = Theme.CreateFont(size), UseMnemonic = false };
    }

    private static void AttachClick(Control control, Action action)
    {
        control.Cursor = Cursors.Hand;
        control.Click += (_, _) => action();
        foreach (Control child in control.Controls)
        {
            AttachClick(child, action);
        }
    }
}
