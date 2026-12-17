using ChudoObuv.Models;
using ChudoObuv.Validators;
using PracticeDemoExam.Models;

namespace ChudoObuv.Forms;

public class CartForm : BaseForm
{
    private readonly AppServices services;
    private readonly DataGridView grid = Theme.CreateGrid();
    private readonly Label totalLabel = new() { AutoSize = true, Font = Theme.CreateFont(14, FontStyle.Bold) };
    private readonly TextBox lastNameBox = new() { Width = 200, MaxLength = 50, PlaceholderText = "Фамилия" };
    private readonly TextBox firstNameBox = new() { Width = 200, MaxLength = 50, PlaceholderText = "Имя" };
    private readonly TextBox middleNameBox = new() { Width = 200, MaxLength = 50, PlaceholderText = "Отчество" };

    public CartForm(AppServices services) : base("Оформление заказа")
    {
        this.services = services;
        ClientSize = new Size(1000, 560);
        MinimumSize = new Size(820, 450);
        ShowUser(services.Session.FullName);

        grid.ReadOnly = false;
        grid.Columns.Add("Product", "Товар");
        grid.Columns.Add("Size", "Размер");
        grid.Columns.Add("Quantity", "Количество (можно изменить)");
        grid.Columns.Add("Price", "Цена, ₽");
        grid.Columns.Add("Total", "Сумма, ₽");
        grid.Columns["Product"]!.FillWeight = 300;
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.ReadOnly = column.Name != "Quantity";
        }
        foreach (OrderItem item in services.Cart.Items)
        {
            int index = grid.Rows.Add($"{item.ProductName} ({item.ManufacturerName})", item.Size.ToString("0.#"), item.Quantity, item.UnitPrice.ToString("N2"), item.LineTotal.ToString("N2"));
            grid.Rows[index].Tag = item;
        }
        grid.CellEndEdit += (_, e) => Messages.Run(() => ChangeQuantity(grid.Rows[e.RowIndex]));

        var customer = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
        customer.Controls.Add(new Label { Text = "Клиент:", AutoSize = true, Anchor = AnchorStyles.Left });
        PersonName name = services.Session.CurrentUser!.Name;
        lastNameBox.Text = name.LastName;
        firstNameBox.Text = name.FirstName;
        middleNameBox.Text = name.MiddleName;
        foreach (TextBox box in new[] { lastNameBox, firstNameBox, middleNameBox })
        {
            box.ReadOnly = !services.Session.CanEnterCustomer;
            box.KeyPress += CheckNameChar;
            customer.Controls.Add(box);
        }

        Button removeButton = Theme.CreateButton("Удалить позицию");
        Button cancelButton = Theme.CreateButton("Отменить заказ");
        Button confirmButton = Theme.CreateButton("Подтвердить заказ", true);
        removeButton.Click += (_, _) => Messages.Run(RemoveItem);
        cancelButton.Click += (_, _) => Messages.Run(CancelOrder);
        confirmButton.Click += (_, _) => Messages.Run(ConfirmOrder);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
        actions.Controls.AddRange(new Control[] { confirmButton, removeButton, cancelButton, totalLabel });

        Content.Controls.Add(grid);
        Content.Controls.Add(customer);
        Content.Controls.Add(actions);
        ShowTotal();
    }

    private void ShowTotal()
    {
        totalLabel.Text = $"Итого: {services.Cart.Total:N2} ₽";
    }

    private void ChangeQuantity(DataGridViewRow row)
    {
        var item = (OrderItem)row.Tag!;
        try
        {
            if (!int.TryParse(Convert.ToString(row.Cells["Quantity"].Value), out int quantity))
            {
                Messages.Warning("Введите количество целым числом, например 2.");
                return;
            }
            services.Cart.SetQuantity(item, quantity);
        }
        finally
        {
            // Некорректный ввод заменяется прежним значением
            row.Cells["Quantity"].Value = item.Quantity;
            row.Cells["Total"].Value = item.LineTotal.ToString("N2");
            ShowTotal();
        }
    }

    private void CheckNameChar(object? sender, KeyPressEventArgs e)
    {
        if (char.IsControl(e.KeyChar) || InputValidator.IsNameChar(e.KeyChar))
        {
            return;
        }
        e.Handled = true;
        Messages.Warning("В ФИО допустимы только буквы, пробел, дефис и апостроф.");
    }

    private void RemoveItem()
    {
        DataGridViewRow? row = grid.CurrentRow;
        if (row?.Tag is not OrderItem item)
        {
            Messages.Warning("Выберите позицию в таблице.");
            return;
        }
        if (!Messages.Confirm($"Удалить «{item.ProductName}» из заказа?"))
        {
            return;
        }
        services.Cart.Remove(item);
        grid.Rows.Remove(row);
        ShowTotal();
    }

    private void CancelOrder()
    {
        if (!Messages.Confirm("Отменить заказ? Все позиции будут удалены."))
        {
            return;
        }
        services.Cart.Clear();
        Close();
    }

    private void ConfirmOrder()
    {
        string middleName = middleNameBox.Text.Trim();
        var customer = new PersonName(lastNameBox.Text.Trim(), firstNameBox.Text.Trim(), middleName.Length > 0 ? middleName : null);
        int orderId = services.Cart.Checkout(customer);
        Messages.Info($"Заказ № {orderId} оформлен {DateTime.Today:dd.MM.yyyy}.");
        Close();
    }
}
