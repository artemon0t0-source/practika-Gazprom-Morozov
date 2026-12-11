using System.Drawing;
using System.Windows.Forms;

namespace PpeOrdersIvanovo
{
    partial class OrderDetailsForm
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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle numberStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle centerStyle = new DataGridViewCellStyle();
            headerPanel = new Panel();
            titleLabel = new Label();
            clientLabel = new Label();
            dateLabel = new Label();
            datePicker = new DateTimePicker();
            saveDateButton = new Button();
            refreshButton = new Button();
            itemsGrid = new DataGridView();
            productColumn = new DataGridViewTextBoxColumn();
            manufacturerColumn = new DataGridViewTextBoxColumn();
            sizeColumn = new DataGridViewTextBoxColumn();
            quantityColumn = new DataGridViewTextBoxColumn();
            priceColumn = new DataGridViewTextBoxColumn();
            amountColumn = new DataGridViewTextBoxColumn();
            removeItemButton = new Button();
            totalLabel = new Label();
            statusLabel = new Label();
            footerPanel = new Panel();
            savedPriceLabel = new Label();
            closeButton = new Button();
            headerPanel.SuspendLayout();
            footerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)itemsGrid).BeginInit();
            SuspendLayout();

            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(210, 246, 231);
            headerStyle.ForeColor = Color.FromArgb(26, 54, 52);
            headerStyle.SelectionBackColor = Color.FromArgb(210, 246, 231);
            headerStyle.SelectionForeColor = Color.FromArgb(26, 54, 52);
            headerStyle.Font = new Font("Calibri", 10F, FontStyle.Bold);
            headerStyle.WrapMode = DataGridViewTriState.True;

            rowStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            rowStyle.BackColor = Color.White;
            rowStyle.ForeColor = Color.FromArgb(26, 54, 52);
            rowStyle.SelectionBackColor = Color.FromArgb(210, 246, 231);
            rowStyle.SelectionForeColor = Color.FromArgb(26, 54, 52);
            rowStyle.Font = new Font("Calibri", 11F);
            rowStyle.Padding = new Padding(6, 2, 6, 2);
            rowStyle.WrapMode = DataGridViewTriState.True;

            numberStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            numberStyle.WrapMode = DataGridViewTriState.False;

            centerStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            headerPanel.Name = "headerPanel";
            headerPanel.Location = new Point(0, 0);
            headerPanel.Size = new Size(1060, 76);
            headerPanel.BackColor = Color.FromArgb(210, 246, 231);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.TabIndex = 0;

            titleLabel.Name = "titleLabel";
            titleLabel.Location = new Point(20, 8);
            titleLabel.Size = new Size(1020, 36);
            titleLabel.Text = "Заказ № —";
            titleLabel.Font = new Font("Calibri", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(26, 54, 52);
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            titleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            clientLabel.Name = "clientLabel";
            clientLabel.Location = new Point(20, 45);
            clientLabel.Size = new Size(1020, 22);
            clientLabel.Text = "Клиент: —";
            clientLabel.Font = new Font("Calibri", 11F);
            clientLabel.ForeColor = Color.FromArgb(65, 91, 87);
            clientLabel.TextAlign = ContentAlignment.MiddleLeft;
            clientLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            dateLabel.Name = "dateLabel";
            dateLabel.Location = new Point(20, 88);
            dateLabel.Size = new Size(120, 37);
            dateLabel.Text = "Дата заказа:";
            dateLabel.Font = new Font("Calibri", 11F, FontStyle.Bold);
            dateLabel.ForeColor = Color.FromArgb(26, 54, 52);
            dateLabel.TextAlign = ContentAlignment.MiddleLeft;

            datePicker.Name = "datePicker";
            datePicker.Location = new Point(144, 94);
            datePicker.Size = new Size(160, 27);
            datePicker.Format = DateTimePickerFormat.Custom;
            datePicker.CustomFormat = "dd.MM.yyyy";
            datePicker.Enabled = false;
            datePicker.TabIndex = 1;
            datePicker.ValueChanged += datePicker_ValueChanged;

            saveDateButton.Name = "saveDateButton";
            saveDateButton.Location = new Point(316, 87);
            saveDateButton.Size = new Size(170, 38);
            saveDateButton.Text = "Изменить дату";
            saveDateButton.BackColor = Color.FromArgb(112, 178, 175);
            saveDateButton.ForeColor = Color.FromArgb(23, 59, 57);
            saveDateButton.Font = new Font("Calibri", 11F, FontStyle.Bold);
            saveDateButton.FlatStyle = FlatStyle.Flat;
            saveDateButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            saveDateButton.UseVisualStyleBackColor = false;
            saveDateButton.Enabled = false;
            saveDateButton.TabIndex = 2;
            saveDateButton.Click += saveDateButton_Click;

            refreshButton.Name = "refreshButton";
            refreshButton.Location = new Point(840, 87);
            refreshButton.Size = new Size(200, 38);
            refreshButton.Text = "Обновить";
            refreshButton.BackColor = Color.White;
            refreshButton.ForeColor = Color.FromArgb(26, 54, 52);
            refreshButton.Font = new Font("Calibri", 11F);
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Enabled = true;
            refreshButton.TabIndex = 3;
            refreshButton.Click += refreshButton_Click;
            refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            itemsGrid.Name = "itemsGrid";
            itemsGrid.Location = new Point(20, 140);
            itemsGrid.Size = new Size(1020, 360);
            itemsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            itemsGrid.AllowUserToAddRows = false;
            itemsGrid.AllowUserToDeleteRows = false;
            itemsGrid.AllowUserToResizeRows = false;
            itemsGrid.AllowUserToOrderColumns = false;
            itemsGrid.BackgroundColor = Color.White;
            itemsGrid.BorderStyle = BorderStyle.FixedSingle;
            itemsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            itemsGrid.GridColor = Color.FromArgb(222, 234, 230);
            itemsGrid.EnableHeadersVisualStyles = false;
            itemsGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            itemsGrid.DefaultCellStyle = rowStyle;
            itemsGrid.ColumnHeadersHeight = 44;
            itemsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            itemsGrid.RowTemplate.Height = 46;
            itemsGrid.ReadOnly = true;
            itemsGrid.MultiSelect = false;
            itemsGrid.RowHeadersVisible = false;
            itemsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            itemsGrid.TabIndex = 5;
            itemsGrid.SelectionChanged += itemsGrid_SelectionChanged;

            productColumn.Name = "productColumn";
            productColumn.HeaderText = "Наименование";
            productColumn.ReadOnly = true;
            productColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            productColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            productColumn.MinimumWidth = 210;

            manufacturerColumn.Name = "manufacturerColumn";
            manufacturerColumn.HeaderText = "Производитель";
            manufacturerColumn.ReadOnly = true;
            manufacturerColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            manufacturerColumn.Width = 144;
            manufacturerColumn.MinimumWidth = 144;

            sizeColumn.Name = "sizeColumn";
            sizeColumn.HeaderText = "Размер";
            sizeColumn.ReadOnly = true;
            sizeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            sizeColumn.Width = 96;
            sizeColumn.MinimumWidth = 96;
            sizeColumn.DefaultCellStyle = centerStyle;

            quantityColumn.Name = "quantityColumn";
            quantityColumn.HeaderText = "Кол-во";
            quantityColumn.ReadOnly = true;
            quantityColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            quantityColumn.Width = 86;
            quantityColumn.MinimumWidth = 86;
            quantityColumn.DefaultCellStyle = centerStyle;

            priceColumn.Name = "priceColumn";
            priceColumn.HeaderText = "Цена, руб.";
            priceColumn.ReadOnly = true;
            priceColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            priceColumn.Width = 125;
            priceColumn.MinimumWidth = 125;
            priceColumn.DefaultCellStyle = numberStyle;

            amountColumn.Name = "amountColumn";
            amountColumn.HeaderText = "Сумма, руб.";
            amountColumn.ReadOnly = true;
            amountColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            amountColumn.Width = 140;
            amountColumn.MinimumWidth = 140;
            amountColumn.DefaultCellStyle = numberStyle;

            removeItemButton.Name = "removeItemButton";
            removeItemButton.Location = new Point(20, 516);
            removeItemButton.Size = new Size(180, 38);
            removeItemButton.Text = "Удалить позицию";
            removeItemButton.BackColor = Color.White;
            removeItemButton.ForeColor = Color.FromArgb(26, 54, 52);
            removeItemButton.Font = new Font("Calibri", 11F);
            removeItemButton.FlatStyle = FlatStyle.Flat;
            removeItemButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            removeItemButton.UseVisualStyleBackColor = false;
            removeItemButton.Enabled = false;
            removeItemButton.TabIndex = 6;
            removeItemButton.Click += removeItemButton_Click;
            removeItemButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            totalLabel.Name = "totalLabel";
            totalLabel.Location = new Point(390, 510);
            totalLabel.Size = new Size(650, 50);
            totalLabel.Text = "Итого: —";
            totalLabel.Font = new Font("Calibri", 18F, FontStyle.Bold);
            totalLabel.ForeColor = Color.FromArgb(26, 54, 52);
            totalLabel.TextAlign = ContentAlignment.MiddleRight;
            totalLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            statusLabel.Name = "statusLabel";
            statusLabel.Location = new Point(20, 559);
            statusLabel.Size = new Size(1020, 33);
            statusLabel.Text = "Загрузка состава заказа...";
            statusLabel.Font = new Font("Calibri", 11F);
            statusLabel.ForeColor = Color.FromArgb(65, 91, 87);
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            footerPanel.Name = "footerPanel";
            footerPanel.Location = new Point(0, 600);
            footerPanel.Size = new Size(1060, 60);
            footerPanel.BackColor = Color.FromArgb(210, 246, 231);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.TabIndex = 7;

            savedPriceLabel.Name = "savedPriceLabel";
            savedPriceLabel.Location = new Point(20, 10);
            savedPriceLabel.Size = new Size(810, 40);
            savedPriceLabel.Text = "В составе заказа показаны цены на момент оформления.";
            savedPriceLabel.Font = new Font("Calibri", 11F);
            savedPriceLabel.ForeColor = Color.FromArgb(65, 91, 87);
            savedPriceLabel.TextAlign = ContentAlignment.MiddleLeft;
            savedPriceLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            closeButton.Name = "closeButton";
            closeButton.Location = new Point(840, 11);
            closeButton.Size = new Size(200, 38);
            closeButton.Text = "К списку заказов";
            closeButton.BackColor = Color.White;
            closeButton.ForeColor = Color.FromArgb(26, 54, 52);
            closeButton.Font = new Font("Calibri", 11F);
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            closeButton.UseVisualStyleBackColor = false;
            closeButton.Enabled = true;
            closeButton.TabIndex = 0;
            closeButton.DialogResult = DialogResult.Cancel;
            closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(clientLabel);
            itemsGrid.Columns.AddRange(new DataGridViewColumn[] { productColumn, manufacturerColumn, sizeColumn, quantityColumn, priceColumn, amountColumn });
            footerPanel.Controls.Add(savedPriceLabel);
            footerPanel.Controls.Add(closeButton);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1060, 660);
            Font = new Font("Calibri", 11F);
            ForeColor = Color.FromArgb(26, 54, 52);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            Name = "OrderDetailsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Состав заказа";
            MinimumSize = new Size(920, 550);
            CancelButton = closeButton;
            Controls.Add(footerPanel);
            Controls.Add(statusLabel);
            Controls.Add(totalLabel);
            Controls.Add(removeItemButton);
            Controls.Add(itemsGrid);
            Controls.Add(refreshButton);
            Controls.Add(saveDateButton);
            Controls.Add(datePicker);
            Controls.Add(dateLabel);
            Controls.Add(headerPanel);
            ((System.ComponentModel.ISupportInitialize)itemsGrid).EndInit();
            headerPanel.ResumeLayout(false);
            footerPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel headerPanel;
        private Label titleLabel;
        private Label clientLabel;
        private Label dateLabel;
        private DateTimePicker datePicker;
        private Button saveDateButton;
        private Button refreshButton;
        private DataGridView itemsGrid;
        private DataGridViewTextBoxColumn productColumn;
        private DataGridViewTextBoxColumn manufacturerColumn;
        private DataGridViewTextBoxColumn sizeColumn;
        private DataGridViewTextBoxColumn quantityColumn;
        private DataGridViewTextBoxColumn priceColumn;
        private DataGridViewTextBoxColumn amountColumn;
        private Button removeItemButton;
        private Label totalLabel;
        private Label statusLabel;
        private Panel footerPanel;
        private Label savedPriceLabel;
        private Button closeButton;
    }
}
