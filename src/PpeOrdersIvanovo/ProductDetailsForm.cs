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
    public partial class ProductDetailsForm : Form
    {
        private readonly int productId;
        private readonly OrderDraft? draft;
        private CatalogProduct? product;
        private static readonly CultureInfo russianCulture = CultureInfo.GetCultureInfo("ru-RU");

        public ProductDetailsForm()
        {
            InitializeComponent();
        }

        internal ProductDetailsForm(int productId, OrderDraft draft) : this()
        {
            this.productId = productId;
            this.draft = draft;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (draft == null)
                return;

            try
            {
                product = CatalogRepository.GetProduct(productId);

                if (product == null)
                {
                    UiMessages.ShowWarning(this, "Модель больше не найдена в каталоге. Обновите список.");
                    Close();
                    return;
                }

                List<ProductSize> sizes = CatalogRepository.GetProductSizes(productId);

                productPictureBox.Image = ProductImages.Decode(product.ImageData) ?? ProductImages.CreatePlaceholder();
                productNameLabel.Text = product.ProductName;
                categoryLabel.Text = "Категория: " + product.CategoryName;
                manufacturerLabel.Text = "Производитель: " + product.Manufacturer;
                compositionLabel.Text = "Состав: " + product.Composition;
                descriptionTextBox.Text = product.Description;
                priceLabel.Text = product.FinalPrice.ToString("N2", russianCulture) + " руб.";
                discountLabel.Text = "Базовая цена: " + product.BasePrice.ToString("N2", russianCulture) +
                    " руб.\nСкидка: " + product.DiscountPercent + " %";
                totalStockLabel.Text = "Суммарный остаток модели: " + product.TotalStock + " ед.";

                sizeComboBox.DisplayMember = "DisplayText";
                sizeComboBox.DataSource = sizes;
                sizeComboBox.SelectedIndex = sizes.Count == 0 ? -1 : 0;

                for (int i = 0; i < sizes.Count; i++)
                {
                    if (sizes[i].StockQuantity > draft.GetQuantity(sizes[i].ProductItemId))
                    {
                        sizeComboBox.SelectedIndex = i;
                        break;
                    }
                }

                addButton.Enabled = sizes.Count > 0;
                UpdateSelection();
            }
            catch (Exception ex)
            {
                UiMessages.ShowDatabaseError(this, ex);
                Close();
            }
        }

        private void UpdateSelection()
        {
            if (draft == null || product == null)
                return;

            ProductSize? size = sizeComboBox.SelectedItem as ProductSize;

            if (size == null)
            {
                stockLabel.Text = "Для модели не задан размерный ряд.";
                amountLabel.Text = "Сумма: —";
                return;
            }

            int inOrder = draft.GetQuantity(size.ProductItemId);
            int canAdd = Math.Max(0, size.StockQuantity - inOrder);
            stockLabel.Text = "На складе: " + size.StockQuantity + " ед.; в заказе: " +
                inOrder + "; можно добавить: " + canAdd + " ед.";

            if (QuantityInput.TryGetQuantity(quantityTextBox.Text, out int quantity) && quantity <= canAdd)
                amountLabel.Text = "Сумма: " + (product.FinalPrice * quantity).ToString("N2", russianCulture) + " руб.";
            else
                amountLabel.Text = "Сумма: —";
        }

        private void selectionChanged(object? sender, EventArgs e)
        {
            UpdateSelection();
        }

        private void addButton_Click(object? sender, EventArgs e)
        {
            if (draft == null || product == null)
                return;

            ProductSize? size = sizeComboBox.SelectedItem as ProductSize;

            if (size == null)
            {
                UiMessages.ShowWarning(this, "Выберите размер товара.");
                return;
            }

            try
            {
                int quantity = QuantityInput.GetQuantity(quantityTextBox.Text);
                draft.Add(product, size, quantity);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                UiMessages.ShowWarning(this, ex.Message);
                quantityTextBox.Focus();
                quantityTextBox.SelectAll();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Image? image = productPictureBox.Image;
            productPictureBox.Image = null;

            if (image != null)
                image.Dispose();

            base.OnFormClosed(e);
        }
    }
}
