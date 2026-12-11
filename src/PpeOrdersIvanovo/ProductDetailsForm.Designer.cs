using System.Drawing;
using System.Windows.Forms;

namespace PpeOrdersIvanovo
{
    partial class ProductDetailsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            headerPanel = new Panel();
            titleLabel = new Label();
            subtitleLabel = new Label();
            productPictureBox = new PictureBox();
            priceLabel = new Label();
            discountLabel = new Label();
            totalStockLabel = new Label();
            productNameLabel = new Label();
            categoryLabel = new Label();
            manufacturerLabel = new Label();
            compositionLabel = new Label();
            descriptionLabel = new Label();
            descriptionTextBox = new TextBox();
            selectionPanel = new Panel();
            sizeLabel = new Label();
            sizeComboBox = new ComboBox();
            quantityLabel = new Label();
            quantityTextBox = new TextBox();
            stockLabel = new Label();
            amountLabel = new Label();
            backButton = new Button();
            addButton = new Button();
            headerPanel.SuspendLayout();
            selectionPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)productPictureBox).BeginInit();
            SuspendLayout();

            headerPanel.Name = "headerPanel";
            headerPanel.Location = new Point(0, 0);
            headerPanel.Size = new Size(880, 76);
            headerPanel.BackColor = Color.FromArgb(210, 246, 231);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.TabIndex = 0;

            titleLabel.Name = "titleLabel";
            titleLabel.Location = new Point(20, 9);
            titleLabel.Size = new Size(840, 36);
            titleLabel.Text = "Карточка товара";
            titleLabel.Font = new Font("Calibri", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(26, 54, 52);
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;

            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Location = new Point(20, 46);
            subtitleLabel.Size = new Size(840, 22);
            subtitleLabel.Text = "Выберите размер и укажите количество.";
            subtitleLabel.Font = new Font("Calibri", 11F);
            subtitleLabel.ForeColor = Color.FromArgb(65, 91, 87);
            subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;

            productPictureBox.Name = "productPictureBox";
            productPictureBox.Location = new Point(20, 96);
            productPictureBox.Size = new Size(260, 204);
            productPictureBox.BackColor = Color.FromArgb(239, 246, 244);
            productPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            productPictureBox.TabStop = false;
            productPictureBox.BorderStyle = BorderStyle.FixedSingle;

            priceLabel.Name = "priceLabel";
            priceLabel.Location = new Point(20, 316);
            priceLabel.Size = new Size(260, 36);
            priceLabel.Text = "Цена, руб.";
            priceLabel.Font = new Font("Calibri", 18F, FontStyle.Bold);
            priceLabel.ForeColor = Color.FromArgb(26, 54, 52);
            priceLabel.TextAlign = ContentAlignment.MiddleLeft;

            discountLabel.Name = "discountLabel";
            discountLabel.Location = new Point(20, 357);
            discountLabel.Size = new Size(260, 56);
            discountLabel.Text = "Базовая цена / скидка";
            discountLabel.Font = new Font("Calibri", 11F);
            discountLabel.ForeColor = Color.FromArgb(65, 91, 87);
            discountLabel.TextAlign = ContentAlignment.MiddleLeft;

            totalStockLabel.Name = "totalStockLabel";
            totalStockLabel.Location = new Point(20, 425);
            totalStockLabel.Size = new Size(260, 55);
            totalStockLabel.Text = "Суммарный остаток модели";
            totalStockLabel.Font = new Font("Calibri", 11F);
            totalStockLabel.ForeColor = Color.FromArgb(26, 54, 52);
            totalStockLabel.TextAlign = ContentAlignment.MiddleLeft;

            productNameLabel.Name = "productNameLabel";
            productNameLabel.Location = new Point(304, 92);
            productNameLabel.Size = new Size(556, 50);
            productNameLabel.Text = "Наименование модели";
            productNameLabel.Font = new Font("Calibri", 17F, FontStyle.Bold);
            productNameLabel.ForeColor = Color.FromArgb(26, 54, 52);
            productNameLabel.TextAlign = ContentAlignment.MiddleLeft;

            categoryLabel.Name = "categoryLabel";
            categoryLabel.Location = new Point(304, 145);
            categoryLabel.Size = new Size(556, 30);
            categoryLabel.Text = "Категория";
            categoryLabel.Font = new Font("Calibri", 11F);
            categoryLabel.ForeColor = Color.FromArgb(26, 54, 52);
            categoryLabel.TextAlign = ContentAlignment.MiddleLeft;

            manufacturerLabel.Name = "manufacturerLabel";
            manufacturerLabel.Location = new Point(304, 180);
            manufacturerLabel.Size = new Size(556, 34);
            manufacturerLabel.Text = "Производитель";
            manufacturerLabel.Font = new Font("Calibri", 11F);
            manufacturerLabel.ForeColor = Color.FromArgb(26, 54, 52);
            manufacturerLabel.TextAlign = ContentAlignment.MiddleLeft;

            compositionLabel.Name = "compositionLabel";
            compositionLabel.Location = new Point(304, 216);
            compositionLabel.Size = new Size(556, 70);
            compositionLabel.Text = "Состав";
            compositionLabel.Font = new Font("Calibri", 11F);
            compositionLabel.ForeColor = Color.FromArgb(26, 54, 52);
            compositionLabel.TextAlign = ContentAlignment.MiddleLeft;

            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Location = new Point(304, 288);
            descriptionLabel.Size = new Size(556, 24);
            descriptionLabel.Text = "Описание";
            descriptionLabel.Font = new Font("Calibri", 11F, FontStyle.Bold);
            descriptionLabel.ForeColor = Color.FromArgb(26, 54, 52);
            descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Location = new Point(304, 320);
            descriptionTextBox.Size = new Size(556, 160);
            descriptionTextBox.BackColor = Color.White;
            descriptionTextBox.ForeColor = Color.FromArgb(26, 54, 52);
            descriptionTextBox.BorderStyle = BorderStyle.FixedSingle;
            descriptionTextBox.Multiline = true;
            descriptionTextBox.ReadOnly = true;
            descriptionTextBox.ScrollBars = ScrollBars.Vertical;
            descriptionTextBox.TabStop = false;
            descriptionTextBox.Text = "Описание выбранной модели товара.";

            selectionPanel.Name = "selectionPanel";
            selectionPanel.Location = new Point(0, 496);
            selectionPanel.Size = new Size(880, 154);
            selectionPanel.BackColor = Color.FromArgb(210, 246, 231);
            selectionPanel.Dock = DockStyle.Bottom;
            selectionPanel.TabIndex = 1;

            sizeLabel.Name = "sizeLabel";
            sizeLabel.Location = new Point(20, 8);
            sizeLabel.Size = new Size(350, 22);
            sizeLabel.Text = "Размер";
            sizeLabel.Font = new Font("Calibri", 11F, FontStyle.Bold);
            sizeLabel.ForeColor = Color.FromArgb(26, 54, 52);
            sizeLabel.TextAlign = ContentAlignment.MiddleLeft;

            sizeComboBox.Name = "sizeComboBox";
            sizeComboBox.Location = new Point(20, 35);
            sizeComboBox.Size = new Size(350, 27);
            sizeComboBox.BackColor = Color.White;
            sizeComboBox.ForeColor = Color.FromArgb(26, 54, 52);
            sizeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            sizeComboBox.FlatStyle = FlatStyle.Flat;
            sizeComboBox.FormattingEnabled = true;
            sizeComboBox.TabIndex = 0;
            sizeComboBox.SelectedIndexChanged += selectionChanged;

            quantityLabel.Name = "quantityLabel";
            quantityLabel.Location = new Point(390, 8);
            quantityLabel.Size = new Size(160, 22);
            quantityLabel.Text = "Количество, ед.";
            quantityLabel.Font = new Font("Calibri", 11F, FontStyle.Bold);
            quantityLabel.ForeColor = Color.FromArgb(26, 54, 52);
            quantityLabel.TextAlign = ContentAlignment.MiddleLeft;

            quantityTextBox.Name = "quantityTextBox";
            quantityTextBox.Location = new Point(390, 35);
            quantityTextBox.Size = new Size(154, 27);
            quantityTextBox.BackColor = Color.White;
            quantityTextBox.ForeColor = Color.FromArgb(26, 54, 52);
            quantityTextBox.BorderStyle = BorderStyle.FixedSingle;
            quantityTextBox.MaxLength = 11;
            quantityTextBox.Text = "1";
            quantityTextBox.TabIndex = 1;
            quantityTextBox.TextChanged += selectionChanged;

            stockLabel.Name = "stockLabel";
            stockLabel.Location = new Point(20, 66);
            stockLabel.Size = new Size(840, 40);
            stockLabel.Text = "Остаток выбранного размера";
            stockLabel.Font = new Font("Calibri", 11F);
            stockLabel.ForeColor = Color.FromArgb(65, 91, 87);
            stockLabel.TextAlign = ContentAlignment.MiddleLeft;

            amountLabel.Name = "amountLabel";
            amountLabel.Location = new Point(562, 13);
            amountLabel.Size = new Size(298, 48);
            amountLabel.Text = "Сумма: —";
            amountLabel.Font = new Font("Calibri", 14F, FontStyle.Bold);
            amountLabel.ForeColor = Color.FromArgb(26, 54, 52);
            amountLabel.TextAlign = ContentAlignment.MiddleRight;

            backButton.Name = "backButton";
            backButton.Location = new Point(20, 110);
            backButton.Size = new Size(140, 34);
            backButton.Text = "Назад";
            backButton.BackColor = Color.White;
            backButton.ForeColor = Color.FromArgb(26, 54, 52);
            backButton.Font = new Font("Calibri", 11F);
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            backButton.UseVisualStyleBackColor = false;
            backButton.Enabled = true;
            backButton.TabIndex = 3;
            backButton.DialogResult = DialogResult.Cancel;

            addButton.Name = "addButton";
            addButton.Location = new Point(650, 110);
            addButton.Size = new Size(210, 34);
            addButton.Text = "Добавить в заказ";
            addButton.BackColor = Color.FromArgb(112, 178, 175);
            addButton.ForeColor = Color.FromArgb(23, 59, 57);
            addButton.Font = new Font("Calibri", 11F, FontStyle.Bold);
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            addButton.UseVisualStyleBackColor = false;
            addButton.Enabled = false;
            addButton.TabIndex = 2;
            addButton.Click += addButton_Click;

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subtitleLabel);
            selectionPanel.Controls.Add(sizeLabel);
            selectionPanel.Controls.Add(sizeComboBox);
            selectionPanel.Controls.Add(quantityLabel);
            selectionPanel.Controls.Add(quantityTextBox);
            selectionPanel.Controls.Add(stockLabel);
            selectionPanel.Controls.Add(amountLabel);
            selectionPanel.Controls.Add(backButton);
            selectionPanel.Controls.Add(addButton);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(880, 650);
            Font = new Font("Calibri", 11F);
            ForeColor = Color.FromArgb(26, 54, 52);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProductDetailsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Карточка товара";
            CancelButton = backButton;
            AcceptButton = addButton;
            Controls.Add(selectionPanel);
            Controls.Add(descriptionTextBox);
            Controls.Add(descriptionLabel);
            Controls.Add(compositionLabel);
            Controls.Add(manufacturerLabel);
            Controls.Add(categoryLabel);
            Controls.Add(productNameLabel);
            Controls.Add(totalStockLabel);
            Controls.Add(discountLabel);
            Controls.Add(priceLabel);
            Controls.Add(productPictureBox);
            Controls.Add(headerPanel);
            ((System.ComponentModel.ISupportInitialize)productPictureBox).EndInit();
            headerPanel.ResumeLayout(false);
            selectionPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel headerPanel;
        private Label titleLabel;
        private Label subtitleLabel;
        private PictureBox productPictureBox;
        private Label priceLabel;
        private Label discountLabel;
        private Label totalStockLabel;
        private Label productNameLabel;
        private Label categoryLabel;
        private Label manufacturerLabel;
        private Label compositionLabel;
        private Label descriptionLabel;
        private TextBox descriptionTextBox;
        private Panel selectionPanel;
        private Label sizeLabel;
        private ComboBox sizeComboBox;
        private Label quantityLabel;
        private TextBox quantityTextBox;
        private Label stockLabel;
        private Label amountLabel;
        private Button backButton;
        private Button addButton;
    }
}
