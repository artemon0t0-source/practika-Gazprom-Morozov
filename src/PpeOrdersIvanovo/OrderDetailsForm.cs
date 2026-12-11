using System;
using System.Globalization;
using System.Windows.Forms;
using PpeOrdersIvanovo.DataAccess;
using PpeOrdersIvanovo.Helpers;
using PpeOrdersIvanovo.Models;

namespace PpeOrdersIvanovo
{
    public partial class OrderDetailsForm : Form
    {
        private readonly UserAccount? currentUser;
        private readonly int orderId;
        private OrderDetails? order;
        private bool dataReady;
        private bool updatingControls;
        private static readonly CultureInfo russianCulture = CultureInfo.GetCultureInfo("ru-RU");

        public OrderDetailsForm()
        {
            InitializeComponent();
        }

        internal OrderDetailsForm(UserAccount user, int orderId) : this()
        {
            currentUser = user;
            this.orderId = orderId;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (currentUser == null || !OrderManagementRepository.CanManageOrders(currentUser))
            {
                UiMessages.ShowWarning(this, "Просматривать заказы может только менеджер или администратор.");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            titleLabel.Text = "Заказ № " + orderId;
            Text = titleLabel.Text;
            ReloadDetails();
        }

        private SavedOrderItem? GetSelectedItem()
        {
            if (itemsGrid.SelectedRows.Count == 0)
                return null;

            return itemsGrid.SelectedRows[0].Tag as SavedOrderItem;
        }

        private void ReloadDetails()
        {
            if (currentUser == null)
                return;

            SavedOrderItem? selected = GetSelectedItem();
            int selectedId = selected == null ? 0 : selected.OrderItemId;
            dataReady = false;
            updatingControls = true;
            order = null;

            try
            {
                itemsGrid.Rows.Clear();
                clientLabel.Text = "Клиент: —";
                totalLabel.Text = "Итого: —";
                order = OrderManagementRepository.GetOrderDetails(currentUser, orderId);

                if (order == null)
                {
                    statusLabel.Text = "Заказ уже отсутствует. Вернитесь к списку заказов.";
                    return;
                }

                clientLabel.Text = "Клиент: " + order.Summary.ClientFullName;
                datePicker.Value = order.Summary.OrderDate;
                int rowToSelect = -1;

                foreach (SavedOrderItem item in order.Items)
                {
                    int index = itemsGrid.Rows.Add(
                        item.ProductName,
                        item.Manufacturer,
                        item.SizeValue,
                        item.Quantity,
                        item.UnitPrice.ToString("N2", russianCulture),
                        item.LineTotal.ToString("N2", russianCulture));

                    itemsGrid.Rows[index].Tag = item;

                    if (item.OrderItemId == selectedId)
                        rowToSelect = index;
                }

                itemsGrid.ClearSelection();

                if (itemsGrid.Rows.Count > 0)
                {
                    if (rowToSelect < 0)
                        rowToSelect = 0;

                    itemsGrid.CurrentCell = itemsGrid.Rows[rowToSelect].Cells[0];
                    itemsGrid.Rows[rowToSelect].Selected = true;
                }

                totalLabel.Text = "Итого: " + order.Summary.Total.ToString("N2", russianCulture) + " руб.";
                dataReady = true;
                UpdateStatus();
            }
            catch (Exception ex)
            {
                itemsGrid.Rows.Clear();
                order = null;
                statusLabel.Text = "Данные недоступны. Нажмите «Обновить».";
                UiMessages.ShowDatabaseError(this, ex);
            }
            finally
            {
                updatingControls = false;
                UpdateActions();
            }
        }

        private void UpdateStatus()
        {
            if (order == null)
                return;

            string mode = OrderManagementRepository.CanEditOrder(currentUser)
                ? "Администратор: можно изменить дату или удалить позицию."
                : "Менеджер: только просмотр даты и состава.";
            statusLabel.Text = "Позиций: " + order.Items.Count + ". " + mode;
        }

        private void UpdateActions()
        {
            bool admin = OrderManagementRepository.CanEditOrder(currentUser);
            bool editable = admin && dataReady && order != null;
            datePicker.Visible = dataReady;
            datePicker.Enabled = editable;
            saveDateButton.Visible = admin;
            saveDateButton.Enabled = editable && order != null &&
                datePicker.Value.Date != order.Summary.OrderDate.Date;
            removeItemButton.Visible = admin;
            removeItemButton.Enabled = editable && GetSelectedItem() != null;
        }

        private void datePicker_ValueChanged(object? sender, EventArgs e)
        {
            if (!updatingControls && currentUser != null)
                UpdateActions();
        }

        private void itemsGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (!updatingControls && currentUser != null)
                UpdateActions();
        }

        private void refreshButton_Click(object? sender, EventArgs e)
        {
            ReloadDetails();
        }

        private void saveDateButton_Click(object? sender, EventArgs e)
        {
            if (currentUser == null || order == null || !dataReady ||
                !OrderManagementRepository.CanEditOrder(currentUser))
                return;

            DateTime newDate = datePicker.Value.Date;

            if (newDate == order.Summary.OrderDate.Date)
                return;

            DialogResult answer = MessageBox.Show(this,
                "Изменить дату заказа № " + orderId + " с " +
                order.Summary.OrderDate.ToString("dd.MM.yyyy", russianCulture) + " на " +
                newDate.ToString("dd.MM.yyyy", russianCulture) + "?\n" +
                "Цены сохранённых позиций не изменятся.",
                "Изменение даты", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                OrderManagementRepository.ChangeOrderDate(currentUser, orderId, newDate);
            }
            catch (InvalidOperationException ex)
            {
                UiMessages.ShowWarning(this, ex.Message);
                ReloadDetails();
                return;
            }
            catch (Exception ex)
            {
                UiMessages.ShowDatabaseError(this, ex);
                return;
            }

            ReloadDetails();

            if (dataReady)
                statusLabel.Text = "Дата заказа сохранена. Сумма и цены позиций не изменены.";
        }

        private void removeItemButton_Click(object? sender, EventArgs e)
        {
            if (currentUser == null || order == null || !dataReady ||
                !OrderManagementRepository.CanEditOrder(currentUser))
                return;

            SavedOrderItem? item = GetSelectedItem();

            if (item == null)
                return;

            if (order.Items.Count <= 1)
            {
                UiMessages.ShowWarning(this,
                    "Последнюю позицию удалить нельзя. Для отмены покупки удалите заказ целиком.");
                return;
            }

            DialogResult answer = MessageBox.Show(this,
                "Удалить из заказа № " + orderId + " позицию «" + item.ProductName +
                "»?\nРазмер: " + item.SizeValue + "; количество: " + item.Quantity +
                ".\nУказанное количество будет возвращено на склад.",
                "Удаление позиции", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                OrderManagementRepository.DeleteOrderItem(currentUser, orderId, item.OrderItemId);
            }
            catch (InvalidOperationException ex)
            {
                UiMessages.ShowWarning(this, ex.Message);
                ReloadDetails();
                return;
            }
            catch (Exception ex)
            {
                UiMessages.ShowDatabaseError(this, ex);
                return;
            }

            ReloadDetails();

            if (dataReady)
                statusLabel.Text = "Позиция удалена. Остаток восстановлен, сумма заказа обновлена.";
        }
    }
}
