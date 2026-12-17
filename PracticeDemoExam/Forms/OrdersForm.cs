using ChudoObuv.Models;

namespace ChudoObuv.Forms;

public class OrdersForm : BaseForm
{
    private readonly AppServices services;
    private readonly DataGridView grid = Theme.CreateGrid();

    public OrdersForm(AppServices services) : base("Список заказов")
    {
        this.services = services;
        ClientSize = new Size(900, 560);
        MinimumSize = new Size(700, 400);
        ShowUser(services.Session.FullName);

        grid.Columns.Add("Number", "№");
        grid.Columns.Add("Date", "Дата заказа");
        grid.Columns.Add("Customer", "ФИО клиента");
        grid.Columns.Add("Total", "Сумма, ₽");
        grid.Columns["Customer"]!.FillWeight = 300;
        grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                Messages.Run(OpenOrder);
            }
        };

        Button addButton = Theme.CreateButton("Добавить заказ", true);
        Button openButton = Theme.CreateButton("Состав заказа");
        Button deleteButton = Theme.CreateButton("Удалить заказ");
        addButton.Click += (_, _) => AddOrder();
        openButton.Click += (_, _) => Messages.Run(OpenOrder);
        deleteButton.Click += (_, _) => Messages.Run(DeleteOrder);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
        actions.Controls.AddRange(new Control[] { addButton, openButton, deleteButton });

        Content.Controls.Add(grid);
        Content.Controls.Add(actions);
        Load += (_, _) => Messages.Run(LoadOrders);
    }

    private void LoadOrders()
    {
        grid.Rows.Clear();
        foreach (Order order in services.Orders.GetAll())
        {
            int index = grid.Rows.Add(order.OrderId, order.OrderDate.ToString("dd.MM.yyyy"), order.CustomerFullName, order.Total.ToString("N2"));
            grid.Rows[index].Tag = order;
        }
    }

    private Order? GetSelected()
    {
        var order = grid.CurrentRow?.Tag as Order;
        if (order is null)
        {
            Messages.Warning("Выберите заказ в списке.");
        }
        return order;
    }

    private void AddOrder()
    {
        Messages.Info("Выберите товары в каталоге, затем откройте «Корзину», укажите ФИО клиента и подтвердите заказ.");
        Close();
    }

    private void OpenOrder()
    {
        Order? order = GetSelected();
        if (order is null)
        {
            return;
        }
        using (var form = new OrderEditForm(services, order))
        {
            form.ShowDialog(this);
        }
        LoadOrders();
    }

    private void DeleteOrder()
    {
        Order? order = GetSelected();
        if (order is null || !Messages.Confirm($"Удалить заказ № {order.OrderId}? Действие необратимо, товары вернутся на склад."))
        {
            return;
        }
        services.Orders.Delete(order.OrderId);
        LoadOrders();
        Messages.Info("Заказ удалён.");
    }
}
