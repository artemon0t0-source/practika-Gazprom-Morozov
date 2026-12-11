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
    public partial class Form1 : Form
    {
        private UserAccount? currentUser;
        private readonly OrderDraft orderDraft = new OrderDraft();
        private bool updatingFilters;
        private bool returnToOrders;
        private bool databaseErrorShown;
        private Image? placeholderImage;
        private readonly List<Image> productImages = new List<Image>();
        private static readonly CultureInfo russianCulture = CultureInfo.GetCultureInfo("ru-RU");

        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            UpdateAccess();
            ResetFilters();
            ReloadCatalog(true);
        }

        private void UpdateAccess()
        {
            bool signedIn = currentUser != null;
            searchTextBox.Enabled = signedIn;
            categoryComboBox.Enabled = signedIn;
            sortComboBox.Enabled = signedIn;
            openProductButton.Enabled = signedIn;
            orderButton.Enabled = signedIn;
            bool staff = OrderManagementRepository.CanManageOrders(currentUser);
            ordersListButton.Enabled = staff;
            ordersListButton.Visible = staff;

            // Используем фактические координаты элементов после масштабирования DPI.
            orderHintLabel.Left = (staff ? ordersListButton.Right : orderButton.Right) + openProductButton.Left;
            orderHintLabel.Width = Math.Max(1,
                orderActionsPanel.ClientSize.Width - orderHintLabel.Left - openProductButton.Left);
            UpdateOrderButton();

            if (currentUser == null)
            {
                accountLabel.Text = "Гость\nВход для поиска и фильтрации";
                authButton.Text = "Войти";
                return;
            }

            accountLabel.Text = currentUser.FullName + "\n" + currentUser.RoleName;
            authButton.Text = "Выйти";
        }

        private void ResetFilters()
        {
            updatingFilters = true;

            try
            {
                searchTextBox.Clear();

                if (categoryComboBox.Items.Count > 0)
                    categoryComboBox.SelectedIndex = 0;

                sortComboBox.SelectedIndex = 0;
            }
            finally
            {
                updatingFilters = false;
            }
        }

        private int GetSelectedCategoryId()
        {
            CatalogCategory? category = categoryComboBox.SelectedItem as CatalogCategory;

            if (category == null)
                return 0;

            return category.CategoryId;
        }

        private void LoadCategories()
        {
            int selectedId = GetSelectedCategoryId();
            List<CatalogCategory> categories = CatalogRepository.GetCategories();
            CatalogCategory allCategories = new CatalogCategory();
            allCategories.CategoryId = 0;
            allCategories.CategoryName = "Все категории";
            categories.Insert(0, allCategories);

            updatingFilters = true;

            try
            {
                categoryComboBox.DisplayMember = "CategoryName";
                categoryComboBox.ValueMember = "CategoryId";
                categoryComboBox.DataSource = categories;
                categoryComboBox.SelectedIndex = 0;

                for (int i = 0; i < categories.Count; i++)
                {
                    if (categories[i].CategoryId == selectedId)
                    {
                        categoryComboBox.SelectedIndex = i;
                        break;
                    }
                }
            }
            finally
            {
                updatingFilters = false;
            }
        }

        private void ReloadCatalog(bool reloadCategories)
        {
            try
            {
                if (reloadCategories)
                    LoadCategories();

                string search = string.Empty;
                int categoryId = 0;
                int sortIndex = 0;

                if (currentUser != null)
                {
                    search = searchTextBox.Text.Trim();
                    categoryId = GetSelectedCategoryId();
                    sortIndex = sortComboBox.SelectedIndex;
                }

                List<CatalogProduct> products = CatalogRepository.GetProducts(search, categoryId);

                if (sortIndex == 1)
                    products.Sort(ComparePriceAscending);
                else if (sortIndex == 2)
                    products.Sort(ComparePriceDescending);

                DisplayProducts(products);
                databaseErrorShown = false;
            }
            catch (Exception ex)
            {
                ClearProducts();
                statusLabel.Text = "Каталог недоступен. Нажмите «Обновить» для повтора.";

                if (!databaseErrorShown || reloadCategories)
                    UiMessages.ShowDatabaseError(this, ex);

                databaseErrorShown = true;
            }
        }

        private static int ComparePriceAscending(CatalogProduct first, CatalogProduct second)
        {
            int result = first.FinalPrice.CompareTo(second.FinalPrice);

            if (result == 0)
                return first.ProductId.CompareTo(second.ProductId);

            return result;
        }

        private static int ComparePriceDescending(CatalogProduct first, CatalogProduct second)
        {
            int result = second.FinalPrice.CompareTo(first.FinalPrice);

            if (result == 0)
                return first.ProductId.CompareTo(second.ProductId);

            return result;
        }

        private void DisplayProducts(List<CatalogProduct> products)
        {
            ClearProducts();

            if (placeholderImage == null)
                placeholderImage = ProductImages.CreatePlaceholder();

            foreach (CatalogProduct product in products)
            {
                Image? loadedImage = ProductImages.Decode(product.ImageData);
                Image photo = placeholderImage;

                if (loadedImage != null)
                {
                    productImages.Add(loadedImage);
                    photo = loadedImage;
                }

                int index = catalogGrid.Rows.Add(
                    photo,
                    product.CategoryName,
                    product.ProductName,
                    product.Manufacturer,
                    product.Composition,
                    product.FinalPrice.ToString("N2", russianCulture),
                    product.DiscountPercent + " %",
                    product.Availability);

                DataGridViewRow productRow = catalogGrid.Rows[index];
                productRow.Tag = product;
                productRow.Cells["nameColumn"].ToolTipText = product.Description;
                productRow.Cells["compositionColumn"].ToolTipText = product.Composition;
                productRow.Cells["priceColumn"].ToolTipText =
                    "Базовая цена: " + product.BasePrice.ToString("N2", russianCulture) + " руб.";
                productRow.Cells["stockColumn"].ToolTipText =
                    "Суммарный остаток: " + product.TotalStock + " ед.";

                if (product.TotalStock <= 3)
                {
                    productRow.DefaultCellStyle.BackColor = Color.FromArgb(255, 128, 128);
                    productRow.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 128, 128);
                }
            }

            catalogGrid.ClearSelection();

            if (products.Count == 0 && currentUser == null)
                statusLabel.Text = "Каталог пуст.";
            else if (products.Count == 0)
                statusLabel.Text = "Модели не найдены. Измените параметры поиска.";
            else
                statusLabel.Text = "Найдено моделей: " + products.Count;
        }

        private void ClearProducts()
        {
            catalogGrid.Rows.Clear();

            foreach (Image image in productImages)
                image.Dispose();

            productImages.Clear();
        }

        private void FiltersChanged(object? sender, EventArgs e)
        {
            if (updatingFilters || currentUser == null)
                return;

            ReloadCatalog(false);
        }

        private void refreshButton_Click(object? sender, EventArgs e)
        {
            ReloadCatalog(true);
        }

        private void authButton_Click(object? sender, EventArgs e)
        {
            if (currentUser != null)
            {
                if (!ConfirmDiscardDraft())
                    return;

                orderDraft.Clear();
                returnToOrders = false;
                currentUser = null;
                UpdateAccess();
                ResetFilters();
                ReloadCatalog(true);
                return;
            }

            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog(this) == DialogResult.OK)
                {
                    currentUser = loginForm.SignedInUser;
                    UpdateAccess();
                    ResetFilters();
                    ReloadCatalog(true);
                }
            }
        }

        private void UpdateOrderButton()
        {
            orderButton.Text = "Заказ (" + orderDraft.Items.Count + ")";

            if (currentUser == null)
                orderHintLabel.Text = "Войдите в систему, чтобы формировать заказ.";
            else if (returnToOrders)
                orderHintLabel.Text = "Новый заказ: выберите товары, затем нажмите «Заказ».";
            else
                orderHintLabel.Text = "Выберите товар или откройте карточку двойным щелчком.";
        }

        private void OpenProduct(CatalogProduct product)
        {
            if (currentUser == null)
                return;

            using (ProductDetailsForm form = new ProductDetailsForm(product.ProductId, orderDraft))
            {
                form.ShowDialog(this);
            }

            UpdateOrderButton();
        }

        private void openProductButton_Click(object? sender, EventArgs e)
        {
            if (currentUser == null)
                return;

            if (catalogGrid.SelectedRows.Count == 0)
            {
                UiMessages.ShowWarning(this, "Выберите модель товара в каталоге.");
                return;
            }

            CatalogProduct? product = catalogGrid.SelectedRows[0].Tag as CatalogProduct;

            if (product != null)
                OpenProduct(product);
        }

        private void catalogGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (currentUser == null || e.RowIndex < 0)
                return;

            CatalogProduct? product = catalogGrid.Rows[e.RowIndex].Tag as CatalogProduct;

            if (product != null)
                OpenProduct(product);
        }

        private void orderButton_Click(object? sender, EventArgs e)
        {
            if (currentUser == null)
                return;

            int savedOrderId = 0;
            bool cancelled = false;

            using (OrderForm form = new OrderForm(currentUser, orderDraft))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    savedOrderId = form.SavedOrderId;
                    ReloadCatalog(false);
                }
                else
                {
                    cancelled = form.OrderCancelled;
                }
            }

            bool openList = returnToOrders && (savedOrderId > 0 || cancelled);

            if (openList)
                returnToOrders = false;

            UpdateOrderButton();

            if (openList)
                ShowOrdersList(savedOrderId);
        }

        private void ordersListButton_Click(object? sender, EventArgs e)
        {
            ShowOrdersList(0);
        }

        private void ShowOrdersList(int selectedOrderId)
        {
            if (currentUser == null || !OrderManagementRepository.CanManageOrders(currentUser))
                return;

            while (true)
            {
                DialogResult result;

                using (OrdersListForm form = new OrdersListForm(currentUser, selectedOrderId))
                {
                    result = form.ShowDialog(this);
                }

                // Возможные удаления и изменения даты уже сохранены в БД.
                ReloadCatalog(false);

                if (result != DialogResult.Retry)
                    return;

                if (!ConfirmDiscardDraft())
                    continue;

                orderDraft.Clear();
                returnToOrders = true;
                ResetFilters();
                ReloadCatalog(false);
                UpdateOrderButton();
                return;
            }
        }

        private bool ConfirmDiscardDraft()
        {
            if (orderDraft.Items.Count == 0)
                return true;

            DialogResult answer = MessageBox.Show(this,
                "В формируемом заказе остались позиции. Несохранённый заказ будет отменён. Продолжить?",
                "Отмена незавершённого заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return answer == DialogResult.Yes;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !ConfirmDiscardDraft())
                e.Cancel = true;

            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ClearProducts();

            if (placeholderImage != null)
            {
                placeholderImage.Dispose();
                placeholderImage = null;
            }

            base.OnFormClosed(e);
        }
    }
}
