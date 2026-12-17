using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Forms;

public class CatalogForm : BaseForm
{
    private readonly AppServices services;
    private readonly FlowLayoutPanel list = new() { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
    private readonly FlowLayoutPanel toolbar = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 0, 0, 8) };
    private readonly TextBox searchBox = new() { Width = 300, MaxLength = 100, PlaceholderText = "Поиск по наименованию и описанию" };
    private readonly ComboBox categoryBox = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = nameof(Category.Name) };
    private readonly ComboBox sortBox = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label emptyLabel = new() { Text = "Ничего не найдено. Измените запрос или выберите «Все категории».", Dock = DockStyle.Top, AutoSize = true, Visible = false };
    private readonly Dictionary<Product, ProductCard> cards = new();
    private readonly Button cartButton = Theme.CreateButton("Корзина", true);
    private readonly Button ordersButton = Theme.CreateButton("Заказы");
    private List<Product> products = new();

    public CatalogForm(AppServices services) : base("Каталог товаров")
    {
        this.services = services;
        ClientSize = new Size(1000, 700);
        MinimumSize = new Size(820, 500);
        ShowUser(services.Session.FullName);

        // Порядок элементов совпадает с порядком значений SortMode
        sortBox.Items.AddRange(new object[] { "Без сортировки", "Цена: по возрастанию", "Цена: по убыванию" });
        sortBox.SelectedIndex = 0;
        toolbar.Controls.AddRange(new Control[] { searchBox, categoryBox, sortBox });
        toolbar.Controls.Add(cartButton);
        toolbar.Controls.Add(ordersButton);
        ordersButton.Visible = services.Session.CanManageOrders;
        toolbar.Visible = services.Session.CanSearch;
        cartButton.Click += (_, _) => OpenDialog(() => new CartForm(services));
        ordersButton.Click += (_, _) => OpenDialog(() => new OrdersForm(services));

        Content.Controls.Add(list);
        Content.Controls.Add(emptyLabel);
        Content.Controls.Add(toolbar);

        searchBox.TextChanged += (_, _) => Messages.Run(ShowProducts);
        categoryBox.SelectedIndexChanged += (_, _) => Messages.Run(ShowProducts);
        sortBox.SelectedIndexChanged += (_, _) => Messages.Run(ShowProducts);
        list.ClientSizeChanged += (_, _) => ResizeCards();
        Load += (_, _) => Messages.Run(LoadData);
        FormClosing += ConfirmClose;
    }

    private void LoadData()
    {
        var categories = new List<Category> { new() { CategoryId = 0, Name = "Все категории" } };
        categories.AddRange(services.Products.GetCategories());
        foreach (Category category in categories)
        {
            categoryBox.Items.Add(category);
        }
        categoryBox.SelectedIndex = 0;
        LoadProducts();
    }

    private void LoadProducts()
    {
        products = services.Products.GetAll();
        services.Discount.Apply(products, DateTime.Today);
        list.Controls.Clear();
        foreach (ProductCard card in cards.Values)
        {
            card.Dispose();
        }
        cards.Clear();
        foreach (Product product in products)
        {
            cards.Add(product, new ProductCard(product, OpenProduct));
        }
        cartButton.Text = $"Корзина ({services.Cart.Items.Count})";
        ShowProducts();
    }

    private void ShowProducts()
    {
        int? categoryId = categoryBox.SelectedItem is Category category && category.CategoryId > 0 ? category.CategoryId : null;
        List<Product> visible = CatalogFilter.Apply(products, categoryId, searchBox.Text, (SortMode)sortBox.SelectedIndex);
        list.SuspendLayout();
        list.Controls.Clear();
        list.Controls.AddRange(visible.Select(p => (Control)cards[p]).ToArray());
        ResizeCards();
        list.ResumeLayout();
        emptyLabel.Visible = visible.Count == 0;
    }

    private void ResizeCards()
    {
        int width = list.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4;
        foreach (Control card in list.Controls)
        {
            card.Width = width;
        }
    }

    private void OpenProduct(Product product)
    {
        OpenDialog(() => new ProductForm(services, product.ProductId));
    }

    private void OpenDialog(Func<Form> createForm)
    {
        Messages.Run(() =>
        {
            using (Form form = createForm())
            {
                form.ShowDialog(this);
            }
            // Остатки и скидки могли измениться
            LoadProducts();
        });
    }

    private void ConfirmClose(object? sender, FormClosingEventArgs e)
    {
        if (services.Cart.Items.Count > 0 && !Messages.Confirm("Заказ не подтверждён и будет отменён. Выйти из каталога?"))
        {
            e.Cancel = true;
        }
    }
}
