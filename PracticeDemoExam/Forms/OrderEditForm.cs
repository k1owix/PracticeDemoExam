using ChudoObuv.Models;
using ChudoObuv.Validators;

namespace ChudoObuv.Forms;

public class OrderEditForm : BaseForm
{
    private readonly AppServices services;
    private readonly int orderId;
    private readonly DataGridView grid = Theme.CreateGrid();
    private readonly DateTimePicker datePicker = new() { Format = DateTimePickerFormat.Short, Width = 160 };
    private readonly Label totalLabel = new() { AutoSize = true, Font = Theme.CreateFont(14, FontStyle.Bold) };

    public OrderEditForm(AppServices services, Order order) : base($"Заказ № {order.OrderId}")
    {
        this.services = services;
        orderId = order.OrderId;
        ClientSize = new Size(950, 520);
        MinimumSize = new Size(750, 400);
        ShowUser(services.Session.FullName);

        grid.Columns.Add("Product", "Модель (наименование и производство)");
        grid.Columns.Add("Size", "Размер");
        grid.Columns.Add("Quantity", "Количество");
        grid.Columns.Add("Price", "Цена за ед., ₽");
        grid.Columns.Add("Total", "Сумма, ₽");
        grid.Columns["Product"]!.FillWeight = 300;

        datePicker.Value = order.OrderDate;
        datePicker.Enabled = services.Session.CanEditOrders;
        var info = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        info.Controls.Add(new Label { Text = $"Клиент: {order.CustomerFullName}    Дата заказа:", AutoSize = true, Anchor = AnchorStyles.Left, UseMnemonic = false });
        info.Controls.Add(datePicker);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
        if (services.Session.CanEditOrders)
        {
            Button saveButton = Theme.CreateButton("Сохранить дату", true);
            Button removeButton = Theme.CreateButton("Удалить позицию");
            saveButton.Click += (_, _) => Messages.Run(SaveDate);
            removeButton.Click += (_, _) => Messages.Run(RemoveItem);
            actions.Controls.Add(saveButton);
            actions.Controls.Add(removeButton);
        }
        actions.Controls.Add(totalLabel);

        Content.Controls.Add(grid);
        Content.Controls.Add(info);
        Content.Controls.Add(actions);
        Load += (_, _) => Messages.Run(LoadItems);
    }

    private void LoadItems()
    {
        List<OrderItem> items = services.Orders.GetItems(orderId);
        grid.Rows.Clear();
        foreach (OrderItem item in items)
        {
            int index = grid.Rows.Add($"{item.ProductName} ({item.ManufacturerName})", item.Size.ToString("0.#"), item.Quantity, item.UnitPrice.ToString("N2"), item.LineTotal.ToString("N2"));
            grid.Rows[index].Tag = item;
        }
        totalLabel.Text = $"Итого: {items.Sum(i => i.LineTotal):N2} ₽";
    }

    private void SaveDate()
    {
        string? error = InputValidator.ValidateOrderDate(datePicker.Value);
        if (error is not null)
        {
            Messages.Warning(error);
            return;
        }
        services.Orders.UpdateDate(orderId, datePicker.Value.Date);
        Messages.Info("Дата заказа сохранена.");
    }

    private void RemoveItem()
    {
        if (grid.CurrentRow?.Tag is not OrderItem item)
        {
            Messages.Warning("Выберите позицию в таблице.");
            return;
        }
        if (!Messages.Confirm($"Удалить «{item.ProductName}» из заказа? Действие необратимо."))
        {
            return;
        }
        services.Orders.DeleteItem(orderId, item.OrderItemId);
        LoadItems();
    }
}
