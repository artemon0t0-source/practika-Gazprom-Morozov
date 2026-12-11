using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using PpeOrdersIvanovo.DataAccess;
using PpeOrdersIvanovo.Helpers;
using PpeOrdersIvanovo.Models;

namespace PpeOrdersIvanovo
{
    public partial class OrdersListForm : Form
    {
        private readonly UserAccount? currentUser;
        private readonly int initialOrderId;
        private bool updatingControls;
        private bool dataReady;
        private static readonly CultureInfo russianCulture = CultureInfo.GetCultureInfo("ru-RU");

        public OrdersListForm()
        {
            InitializeComponent();
        }

        internal OrdersListForm(UserAccount user, int selectedOrderId) : this()
        {
            currentUser = user;
            initialOrderId = selectedOrderId;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (currentUser == null || !OrderManagementRepository.CanManageOrders(currentUser))
            {
                UiMessages.ShowWarning(this, "Список заказов доступен только менеджеру и администратору.");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            subtitleLabel.Text = currentUser.FullName + " — " + currentUser.RoleName;
            ReloadOrders(initialOrderId);
        }

        private OrderSummary? GetSelectedOrder()
        {
            if (ordersGrid.SelectedRows.Count == 0)
                return null;

            return ordersGrid.SelectedRows[0].Tag as OrderSummary;
        }

        private void ReloadOrders(int preferredOrderId = 0)
        {
            if (currentUser == null)
                return;

            if (preferredOrderId == 0)
            {
                OrderSummary? selected = GetSelectedOrder();
                if (selected != null)
                    preferredOrderId = selected.OrderId;
            }

            dataReady = false;
            updatingControls = true;

            try
            {
                ordersGrid.Rows.Clear();
                List<OrderSummary> orders = OrderManagementRepository.GetOrders(currentUser);
                int rowToSelect = -1;

                foreach (OrderSummary order in orders)
                {
                    int index = ordersGrid.Rows.Add(
                        order.OrderId,
                        order.OrderDate.ToString("dd.MM.yyyy", russianCulture),
                        order.ClientFullName,
                        order.LineCount,
                        order.Total.ToString("N2", russianCulture));

                    ordersGrid.Rows[index].Tag = order;

                    if (order.OrderId == preferredOrderId)
                        rowToSelect = index;
                }

                ordersGrid.ClearSelection();

                if (ordersGrid.Rows.Count > 0)
                {
                    if (rowToSelect < 0)
                        rowToSelect = 0;

                    ordersGrid.CurrentCell = ordersGrid.Rows[rowToSelect].Cells[0];
                    ordersGrid.Rows[rowToSelect].Selected = true;
                }

                statusLabel.Text = orders.Count == 0
                    ? "Заказов пока нет. Можно добавить новый заказ."
                    : "Всего заказов: " + orders.Count + ". Выберите заказ для просмотра состава.";
                dataReady = true;
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Заказы недоступны. Нажмите «Обновить».";
                UiMessages.ShowDatabaseError(this, ex);
            }
            finally
            {
                updatingControls = false;
                UpdateActions();
            }
        }

        private void UpdateActions()
        {
            bool allowed = OrderManagementRepository.CanManageOrders(currentUser) && dataReady;
            bool selected = allowed && GetSelectedOrder() != null;
            addOrderButton.Enabled = allowed;
            detailsButton.Enabled = selected;
            deleteOrderButton.Enabled = selected;
        }

        private void ordersGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (!updatingControls && currentUser != null)
                UpdateActions();
        }

        private void refreshButton_Click(object? sender, EventArgs e)
        {
            ReloadOrders();
        }

        private void addOrderButton_Click(object? sender, EventArgs e)
        {
            if (!dataReady || !OrderManagementRepository.CanManageOrders(currentUser))
                return;

            // Главное окно открывает каталог для нового заказа.
            DialogResult = DialogResult.Retry;
            Close();
        }

        private void OpenSelectedOrder()
        {
            if (currentUser == null || !dataReady ||
                !OrderManagementRepository.CanManageOrders(currentUser))
                return;

            OrderSummary? order = GetSelectedOrder();

            if (order == null)
                return;

            using (OrderDetailsForm form = new OrderDetailsForm(currentUser, order.OrderId))
            {
                form.ShowDialog(this);
            }

            // После просмотра или изменения снова читаем сохранённые данные.
            ReloadOrders(order.OrderId);
        }

        private void detailsButton_Click(object? sender, EventArgs e)
        {
            OpenSelectedOrder();
        }

        private void ordersGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenSelectedOrder();
        }

        private void deleteOrderButton_Click(object? sender, EventArgs e)
        {
            if (currentUser == null || !dataReady ||
                !OrderManagementRepository.CanManageOrders(currentUser))
                return;

            OrderSummary? order = GetSelectedOrder();

            if (order == null)
                return;

            DialogResult answer = MessageBox.Show(this,
                "Удалить заказ № " + order.OrderId + " от " +
                order.OrderDate.ToString("dd.MM.yyyy", russianCulture) + "?\nКлиент: " +
                order.ClientFullName +
                "\nВсе позиции заказа будут удалены, а их количество возвращено на склад.",
                "Удаление заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                OrderManagementRepository.DeleteOrder(currentUser, order.OrderId);
            }
            catch (InvalidOperationException ex)
            {
                UiMessages.ShowWarning(this, ex.Message);
                ReloadOrders();
                return;
            }
            catch (Exception ex)
            {
                UiMessages.ShowDatabaseError(this, ex);
                return;
            }

            ReloadOrders();
            MessageBox.Show(this, "Заказ № " + order.OrderId +
                " удалён. Остатки восстановлены.",
                "Заказ удалён", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
