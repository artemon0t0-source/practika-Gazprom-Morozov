using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using PpeOrdersIvanovo.DataAccess;
using PpeOrdersIvanovo.Helpers;
using PpeOrdersIvanovo.Models;

namespace PpeOrdersIvanovo
{
    public partial class OrderForm : Form
    {
        private readonly UserAccount? currentUser;
        private readonly OrderDraft? draft;
        private bool updatingControls;
        private bool dataReady;
        private static readonly CultureInfo russianCulture = CultureInfo.GetCultureInfo("ru-RU");

        internal int SavedOrderId { get; private set; }
        internal bool OrderCancelled { get; private set; }

        public OrderForm()
        {
            InitializeComponent();
        }

        internal OrderForm(UserAccount user, OrderDraft draft) : this()
        {
            currentUser = user;
            this.draft = draft;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (draft != null && currentUser != null)
                ReloadData();
        }

        private int GetSelectedClientId()
        {
            ClientEntry? client = clientComboBox.SelectedItem as ClientEntry;
            return client == null ? 0 : client.ClientId;
        }

        private OrderDraftItem? GetSelectedItem()
        {
            if (orderGrid.SelectedRows.Count == 0)
                return null;

            return orderGrid.SelectedRows[0].Tag as OrderDraftItem;
        }

        private void ReloadData()
        {
            if (draft == null)
                return;

            dataReady = false;

            try
            {
                List<ClientEntry> clients = OrderRepository.GetClients();
                List<CatalogProduct> products = CatalogRepository.GetProducts(string.Empty, 0);
                List<ProductSize> sizes = CatalogRepository.GetProductSizes(0);
                draft.Refresh(products, sizes);

                int selectedClientId = draft.ClientId;
                updatingControls = true;

                try
                {
                    clientComboBox.DisplayMember = "DisplayText";
                    clientComboBox.ValueMember = "ClientId";
                    clientComboBox.DataSource = clients;
                    clientComboBox.SelectedIndex = -1;

                    for (int i = 0; i < clients.Count; i++)
                    {
                        if (clients[i].ClientId == selectedClientId)
                        {
                            clientComboBox.SelectedIndex = i;
                            break;
                        }
                    }
                }
                finally
                {
                    updatingControls = false;
                }

                draft.ClientId = GetSelectedClientId();
                dataReady = true;
            }
            catch (Exception ex)
            {
                UiMessages.ShowDatabaseError(this, ex);
            }

            RenderOrder();
        }

        private void RenderOrder()
        {
            if (draft == null)
                return;

            OrderDraftItem? selected = GetSelectedItem();
            int selectedId = selected == null ? 0 : selected.ProductItemId;
            int rowToSelect = -1;
            bool insufficientStock = false;
            updatingControls = true;

            try
            {
                orderGrid.Rows.Clear();

                foreach (OrderDraftItem item in draft.Items)
                {
                    int index = orderGrid.Rows.Add(
                        item.ProductName,
                        item.Manufacturer,
                        item.SizeValue,
                        item.Quantity,
                        item.AvailableQuantity,
                        item.UnitPrice.ToString("N2", russianCulture),
                        item.LineTotal.ToString("N2", russianCulture));

                    DataGridViewRow row = orderGrid.Rows[index];
                    row.Tag = item;

                    if (item.ProductItemId == selectedId)
                        rowToSelect = index;

                    if (item.Quantity > item.AvailableQuantity)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 128, 128);
                        row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 128, 128);
                        insufficientStock = true;
                    }
                }

                orderGrid.ClearSelection();

                if (orderGrid.Rows.Count > 0)
                {
                    if (rowToSelect < 0)
                        rowToSelect = 0;

                    orderGrid.CurrentCell = orderGrid.Rows[rowToSelect].Cells[0];
                    orderGrid.Rows[rowToSelect].Selected = true;
                }
            }
            finally
            {
                updatingControls = false;
            }

            totalLabel.Text = "Итого: " + draft.Total.ToString("N2", russianCulture) + " руб.";
            clientComboBox.Enabled = dataReady;
            confirmButton.Enabled = dataReady;

            if (!dataReady)
                statusLabel.Text = "Данные недоступны. Нажмите «Обновить данные».";
            else if (insufficientStock)
                statusLabel.Text = "Красным выделены позиции, превышающие складской остаток.";
            else
                statusLabel.Text = "Позиций в заказе: " + draft.Items.Count +
                    ". Остатки изменятся только после подтверждения.";

            UpdateSelectedItem();
        }

        private void UpdateSelectedItem()
        {
            OrderDraftItem? item = GetSelectedItem();
            quantityTextBox.Text = item == null ? string.Empty : item.Quantity.ToString(russianCulture);
            quantityTextBox.Enabled = dataReady && item != null;
            changeQuantityButton.Enabled = dataReady && item != null;
            removeButton.Enabled = item != null;
        }

        private void clientComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!updatingControls && draft != null)
                draft.ClientId = GetSelectedClientId();
        }

        private void orderGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (!updatingControls && draft != null)
                UpdateSelectedItem();
        }

        private void refreshButton_Click(object? sender, EventArgs e)
        {
            ReloadData();
        }

        private void changeQuantityButton_Click(object? sender, EventArgs e)
        {
            if (draft == null || !dataReady)
                return;

            OrderDraftItem? item = GetSelectedItem();

            if (item == null)
                return;

            try
            {
                int quantity = QuantityInput.GetQuantity(quantityTextBox.Text);
                draft.ChangeQuantity(item.ProductItemId, quantity);
                RenderOrder();
            }
            catch (InvalidOperationException ex)
            {
                UiMessages.ShowWarning(this, ex.Message);
                quantityTextBox.Focus();
                quantityTextBox.SelectAll();
            }
        }

        private void removeButton_Click(object? sender, EventArgs e)
        {
            if (draft == null)
                return;

            OrderDraftItem? item = GetSelectedItem();

            if (item == null)
                return;

            draft.Remove(item.ProductItemId);
            RenderOrder();
        }

        private void cancelOrderButton_Click(object? sender, EventArgs e)
        {
            if (draft == null)
                return;

            if (draft.Items.Count > 0)
            {
                DialogResult answer = MessageBox.Show(this,
                    "Очистить формируемый заказ? Неподтверждённые позиции в базу не записываются.",
                    "Отмена заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                    return;
            }

            draft.Clear();
            OrderCancelled = true;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void confirmButton_Click(object? sender, EventArgs e)
        {
            if (draft == null || currentUser == null || !dataReady)
                return;

            if (draft.Items.Count == 0)
            {
                UiMessages.ShowWarning(this, "Нельзя оформить пустой заказ. Вернитесь в каталог и добавьте позиции.");
                return;
            }

            ClientEntry? client = clientComboBox.SelectedItem as ClientEntry;

            if (client == null)
            {
                UiMessages.ShowWarning(this, "Выберите клиента из списка.");
                clientComboBox.Focus();
                return;
            }

            foreach (OrderDraftItem item in draft.Items)
            {
                if (item.Quantity > item.AvailableQuantity)
                {
                    UiMessages.ShowWarning(this, "Недостаточно товара: " + item.ProductName +
                        ", размер " + item.SizeValue + ". Уменьшите количество или удалите позицию.");
                    return;
                }
            }

            DialogResult answer = MessageBox.Show(this,
                "Оформить заказ для клиента " + client.FullName + "?\nИтоговая сумма: " +
                draft.Total.ToString("N2", russianCulture) + " руб.",
                "Подтверждение заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            int orderId;
            decimal total = draft.Total;

            try
            {
                orderId = OrderRepository.CreateOrder(currentUser, client.ClientId, draft.Items);
            }
            catch (InvalidOperationException ex)
            {
                UiMessages.ShowWarning(this, ex.Message);
                return;
            }
            catch (Exception ex)
            {
                UiMessages.ShowDatabaseError(this, ex);
                return;
            }

            SavedOrderId = orderId;
            draft.Clear();

            MessageBox.Show(this, "Заказ № " + orderId + " успешно оформлен.\nСумма: " +
                total.ToString("N2", russianCulture) + " руб.\nОстатки обновлены.",
                "Заказ оформлен", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
