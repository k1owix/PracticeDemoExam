using ChudoObuv.DataAccess;
using ChudoObuv.Models;

namespace ChudoObuv.Forms;

public class ProductForm : BaseForm
{
    private readonly AppServices services;
    private readonly Product product;
    private readonly ComboBox sizeBox = new() { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown quantityBox = new() { Width = 90, Minimum = 1, Maximum = 1000 };

    public ProductForm(AppServices services, int productId) : base("Карточка товара")
    {
        this.services = services;
        // Данные читаются из базы заново, чтобы показать актуальные остатки
        List<Product> actual = services.Products.GetAll().Where(p => p.ProductId == productId).ToList();
        if (actual.Count == 0)
        {
            throw new BusinessException("Товар не найден. Обновите каталог.");
        }
        services.Discount.Apply(actual, DateTime.Today);
        product = actual[0];

        ClientSize = new Size(900, 640);
        MinimumSize = new Size(800, 500);
        ShowUser(services.Session.FullName);

        var image = new PictureBox { Dock = DockStyle.Left, Width = 320, SizeMode = PictureBoxSizeMode.Zoom, Image = ImageStore.GetProductImage(product.ImageFileName) };
        var details = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(15, 0, 0, 0) };
        string price = product.HasDiscount
            ? $"Цена со скидкой 25%: {product.FinalPrice:N2} ₽ (без скидки {product.Price:N2} ₽)"
            : $"Цена: {product.FinalPrice:N2} ₽";
        string available = product.TotalQuantity > 0 ? product.AvailableSizes : "нет в наличии";
        AddLine(details, product.Name, Theme.CreateFont(16, FontStyle.Bold));
        AddLine(details, $"Производство: {product.ManufacturerName}");
        AddLine(details, $"Категория: {product.CategoryName}");
        AddLine(details, price, Theme.CreateFont(13, FontStyle.Bold));
        AddLine(details, $"Состав: {product.Composition}");
        AddLine(details, $"Описание: {product.Description}");
        AddLine(details, $"Размерный ряд: {product.SizeRange}");
        AddLine(details, $"Доступные размеры: {available}");

        if (services.Session.CanOrder)
        {
            sizeBox.Items.AddRange(product.Sizes.Where(s => s.Quantity > 0).ToArray<object>());
            Button addButton = Theme.CreateButton("В заказ", true);
            addButton.Enabled = sizeBox.Items.Count > 0;
            addButton.Click += (_, _) => Messages.Run(AddToCart);
            var order = new FlowLayoutPanel { AutoSize = true };
            order.Controls.AddRange(new Control[]
            {
                new Label { Text = "Размер:", AutoSize = true, Anchor = AnchorStyles.Left },
                sizeBox,
                new Label { Text = "Количество:", AutoSize = true, Anchor = AnchorStyles.Left },
                quantityBox,
                addButton
            });
            details.Controls.Add(order);
        }

        Content.Controls.Add(details);
        Content.Controls.Add(image);
    }

    private static void AddLine(FlowLayoutPanel panel, string text, Font? font = null)
    {
        var label = new Label { Text = text, AutoSize = true, MaximumSize = new Size(520, 0), Margin = new Padding(3, 0, 3, 8), UseMnemonic = false };
        if (font is not null)
        {
            label.Font = font;
        }
        panel.Controls.Add(label);
    }

    private void AddToCart()
    {
        if (sizeBox.SelectedItem is not ProductSize size)
        {
            Messages.Warning("Выберите размер из списка.");
            return;
        }
        int quantity = (int)quantityBox.Value;
        services.Cart.Add(product, size, quantity);
        Messages.Info($"Добавлено: {product.Name}, размер {size}, {quantity} шт.\nПозиций в заказе: {services.Cart.Items.Count}.");
    }
}
