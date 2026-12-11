using System.Drawing;
using System.Windows.Forms;

namespace PpeOrdersIvanovo
{
    partial class OrderForm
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
            subtitleLabel = new Label();
            clientLabel = new Label();
            clientComboBox = new ComboBox();
            refreshButton = new Button();
            orderGrid = new DataGridView();
            productNameColumn = new DataGridViewTextBoxColumn();
            manufacturerColumn = new DataGridViewTextBoxColumn();
            sizeColumn = new DataGridViewTextBoxColumn();
            quantityColumn = new DataGridViewTextBoxColumn();
            stockColumn = new DataGridViewTextBoxColumn();
            priceColumn = new DataGridViewTextBoxColumn();
            amountColumn = new DataGridViewTextBoxColumn();
            quantityLabel = new Label();
            quantityTextBox = new TextBox();
            changeQuantityButton = new Button();
            removeButton = new Button();
            totalLabel = new Label();
            statusLabel = new Label();
            footerPanel = new Panel();
            backButton = new Button();
            cancelOrderButton = new Button();
            confirmButton = new Button();
            headerPanel.SuspendLayout();
            footerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)orderGrid).BeginInit();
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
            rowStyle.Padding = new Padding(4, 2, 4, 2);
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
            titleLabel.Size = new Size(1020, 38);
            titleLabel.Text = "Формирование заказа";
            titleLabel.Font = new Font("Calibri", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(26, 54, 52);
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;

            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Location = new Point(20, 45);
            subtitleLabel.Size = new Size(1020, 22);
            subtitleLabel.Text = "Черновик хранится в памяти до подтверждения.";
            subtitleLabel.Font = new Font("Calibri", 11F);
            subtitleLabel.ForeColor = Color.FromArgb(65, 91, 87);
            subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;

            clientLabel.Name = "clientLabel";
            clientLabel.Location = new Point(20, 86);
            clientLabel.Size = new Size(610, 24);
            clientLabel.Text = "Клиент (ФИО из справочника)";
            clientLabel.Font = new Font("Calibri", 11F, FontStyle.Bold);
            clientLabel.ForeColor = Color.FromArgb(26, 54, 52);
            clientLabel.TextAlign = ContentAlignment.MiddleLeft;

            clientComboBox.Name = "clientComboBox";
            clientComboBox.Location = new Point(20, 113);
            clientComboBox.Size = new Size(610, 27);
            clientComboBox.BackColor = Color.White;
            clientComboBox.ForeColor = Color.FromArgb(26, 54, 52);
            clientComboBox.FlatStyle = FlatStyle.Flat;
            clientComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            clientComboBox.FormattingEnabled = true;
            clientComboBox.TabIndex = 1;
            clientComboBox.Enabled = false;
            clientComboBox.SelectedIndexChanged += clientComboBox_SelectedIndexChanged;

            refreshButton.Name = "refreshButton";
            refreshButton.Location = new Point(840, 105);
            refreshButton.Size = new Size(200, 38);
            refreshButton.Text = "Обновить данные";
            refreshButton.BackColor = Color.White;
            refreshButton.ForeColor = Color.FromArgb(26, 54, 52);
            refreshButton.Font = new Font("Calibri", 11F);
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Enabled = true;
            refreshButton.TabIndex = 2;
            refreshButton.Click += refreshButton_Click;

            orderGrid.Name = "orderGrid";
            orderGrid.Location = new Point(20, 156);
            orderGrid.Size = new Size(1020, 304);
            orderGrid.AllowUserToAddRows = false;
            orderGrid.AllowUserToDeleteRows = false;
            orderGrid.AllowUserToResizeRows = false;
            orderGrid.AllowUserToOrderColumns = false;
            orderGrid.BackgroundColor = Color.White;
            orderGrid.BorderStyle = BorderStyle.FixedSingle;
            orderGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            orderGrid.GridColor = Color.FromArgb(222, 234, 230);
            orderGrid.EnableHeadersVisualStyles = false;
            orderGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            orderGrid.DefaultCellStyle = rowStyle;
            orderGrid.ColumnHeadersHeight = 44;
            orderGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            orderGrid.RowTemplate.Height = 46;
            orderGrid.ReadOnly = true;
            orderGrid.MultiSelect = false;
            orderGrid.RowHeadersVisible = false;
            orderGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            orderGrid.TabIndex = 3;
            orderGrid.SelectionChanged += orderGrid_SelectionChanged;

            productNameColumn.Name = "productNameColumn";
            productNameColumn.HeaderText = "Наименование";
            productNameColumn.ReadOnly = true;
            productNameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            productNameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            productNameColumn.MinimumWidth = 210;

            manufacturerColumn.Name = "manufacturerColumn";
            manufacturerColumn.HeaderText = "Производитель";
            manufacturerColumn.ReadOnly = true;
            manufacturerColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            manufacturerColumn.Width = 142;
            manufacturerColumn.MinimumWidth = 142;

            sizeColumn.Name = "sizeColumn";
            sizeColumn.HeaderText = "Размер";
            sizeColumn.ReadOnly = true;
            sizeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            sizeColumn.Width = 100;
            sizeColumn.MinimumWidth = 100;
            sizeColumn.DefaultCellStyle = centerStyle;

            quantityColumn.Name = "quantityColumn";
            quantityColumn.HeaderText = "Кол-во";
            quantityColumn.ReadOnly = true;
            quantityColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            quantityColumn.Width = 82;
            quantityColumn.MinimumWidth = 82;
            quantityColumn.DefaultCellStyle = centerStyle;

            stockColumn.Name = "stockColumn";
            stockColumn.HeaderText = "На складе";
            stockColumn.ReadOnly = true;
            stockColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            stockColumn.Width = 96;
            stockColumn.MinimumWidth = 96;
            stockColumn.DefaultCellStyle = centerStyle;

            priceColumn.Name = "priceColumn";
            priceColumn.HeaderText = "Цена, руб.";
            priceColumn.ReadOnly = true;
            priceColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            priceColumn.Width = 115;
            priceColumn.MinimumWidth = 115;
            priceColumn.DefaultCellStyle = numberStyle;

            amountColumn.Name = "amountColumn";
            amountColumn.HeaderText = "Сумма, руб.";
            amountColumn.ReadOnly = true;
            amountColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            amountColumn.Width = 135;
            amountColumn.MinimumWidth = 135;
            amountColumn.DefaultCellStyle = numberStyle;

            quantityLabel.Name = "quantityLabel";
            quantityLabel.Location = new Point(20, 470);
            quantityLabel.Size = new Size(210, 24);
            quantityLabel.Text = "Новое количество";
            quantityLabel.Font = new Font("Calibri", 11F, FontStyle.Bold);
            quantityLabel.ForeColor = Color.FromArgb(26, 54, 52);
            quantityLabel.TextAlign = ContentAlignment.MiddleLeft;

            quantityTextBox.Name = "quantityTextBox";
            quantityTextBox.Location = new Point(20, 500);
            quantityTextBox.Size = new Size(100, 27);
            quantityTextBox.BackColor = Color.White;
            quantityTextBox.ForeColor = Color.FromArgb(26, 54, 52);
            quantityTextBox.BorderStyle = BorderStyle.FixedSingle;
            quantityTextBox.MaxLength = 11;
            quantityTextBox.Enabled = false;
            quantityTextBox.TabIndex = 4;

            changeQuantityButton.Name = "changeQuantityButton";
            changeQuantityButton.Location = new Point(136, 494);
            changeQuantityButton.Size = new Size(184, 38);
            changeQuantityButton.Text = "Изменить количество";
            changeQuantityButton.BackColor = Color.White;
            changeQuantityButton.ForeColor = Color.FromArgb(26, 54, 52);
            changeQuantityButton.Font = new Font("Calibri", 11F);
            changeQuantityButton.FlatStyle = FlatStyle.Flat;
            changeQuantityButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            changeQuantityButton.UseVisualStyleBackColor = false;
            changeQuantityButton.Enabled = false;
            changeQuantityButton.TabIndex = 5;
            changeQuantityButton.Click += changeQuantityButton_Click;

            removeButton.Name = "removeButton";
            removeButton.Location = new Point(334, 494);
            removeButton.Size = new Size(166, 38);
            removeButton.Text = "Удалить позицию";
            removeButton.BackColor = Color.White;
            removeButton.ForeColor = Color.FromArgb(26, 54, 52);
            removeButton.Font = new Font("Calibri", 11F);
            removeButton.FlatStyle = FlatStyle.Flat;
            removeButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            removeButton.UseVisualStyleBackColor = false;
            removeButton.Enabled = false;
            removeButton.TabIndex = 6;
            removeButton.Click += removeButton_Click;

            totalLabel.Name = "totalLabel";
            totalLabel.Location = new Point(520, 481);
            totalLabel.Size = new Size(520, 52);
            totalLabel.Text = "Итого: 0,00 руб.";
            totalLabel.Font = new Font("Calibri", 18F, FontStyle.Bold);
            totalLabel.ForeColor = Color.FromArgb(26, 54, 52);
            totalLabel.TextAlign = ContentAlignment.MiddleRight;

            statusLabel.Name = "statusLabel";
            statusLabel.Location = new Point(20, 541);
            statusLabel.Size = new Size(1020, 31);
            statusLabel.Text = "Позиции заказа";
            statusLabel.Font = new Font("Calibri", 11F);
            statusLabel.ForeColor = Color.FromArgb(65, 91, 87);
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;

            footerPanel.Name = "footerPanel";
            footerPanel.Location = new Point(0, 582);
            footerPanel.Size = new Size(1060, 68);
            footerPanel.BackColor = Color.FromArgb(210, 246, 231);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.TabIndex = 7;

            backButton.Name = "backButton";
            backButton.Location = new Point(20, 15);
            backButton.Size = new Size(160, 38);
            backButton.Text = "Назад в каталог";
            backButton.BackColor = Color.White;
            backButton.ForeColor = Color.FromArgb(26, 54, 52);
            backButton.Font = new Font("Calibri", 11F);
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            backButton.UseVisualStyleBackColor = false;
            backButton.Enabled = true;
            backButton.TabIndex = 0;
            backButton.DialogResult = DialogResult.Cancel;

            cancelOrderButton.Name = "cancelOrderButton";
            cancelOrderButton.Location = new Point(192, 15);
            cancelOrderButton.Size = new Size(170, 38);
            cancelOrderButton.Text = "Отменить заказ";
            cancelOrderButton.BackColor = Color.White;
            cancelOrderButton.ForeColor = Color.FromArgb(26, 54, 52);
            cancelOrderButton.Font = new Font("Calibri", 11F);
            cancelOrderButton.FlatStyle = FlatStyle.Flat;
            cancelOrderButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            cancelOrderButton.UseVisualStyleBackColor = false;
            cancelOrderButton.Enabled = true;
            cancelOrderButton.TabIndex = 1;
            cancelOrderButton.Click += cancelOrderButton_Click;

            confirmButton.Name = "confirmButton";
            confirmButton.Location = new Point(820, 15);
            confirmButton.Size = new Size(220, 38);
            confirmButton.Text = "Подтвердить заказ";
            confirmButton.BackColor = Color.FromArgb(112, 178, 175);
            confirmButton.ForeColor = Color.FromArgb(23, 59, 57);
            confirmButton.Font = new Font("Calibri", 11F, FontStyle.Bold);
            confirmButton.FlatStyle = FlatStyle.Flat;
            confirmButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            confirmButton.UseVisualStyleBackColor = false;
            confirmButton.Enabled = false;
            confirmButton.TabIndex = 2;
            confirmButton.Click += confirmButton_Click;

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subtitleLabel);
            orderGrid.Columns.AddRange(new DataGridViewColumn[] { productNameColumn, manufacturerColumn, sizeColumn, quantityColumn, stockColumn, priceColumn, amountColumn });
            footerPanel.Controls.Add(backButton);
            footerPanel.Controls.Add(cancelOrderButton);
            footerPanel.Controls.Add(confirmButton);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1060, 650);
            Font = new Font("Calibri", 11F);
            ForeColor = Color.FromArgb(26, 54, 52);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OrderForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Формирование заказа";
            CancelButton = backButton;
            Controls.Add(footerPanel);
            Controls.Add(statusLabel);
            Controls.Add(totalLabel);
            Controls.Add(removeButton);
            Controls.Add(changeQuantityButton);
            Controls.Add(quantityTextBox);
            Controls.Add(quantityLabel);
            Controls.Add(orderGrid);
            Controls.Add(refreshButton);
            Controls.Add(clientComboBox);
            Controls.Add(clientLabel);
            Controls.Add(headerPanel);
            ((System.ComponentModel.ISupportInitialize)orderGrid).EndInit();
            headerPanel.ResumeLayout(false);
            footerPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel headerPanel;
        private Label titleLabel;
        private Label subtitleLabel;
        private Label clientLabel;
        private ComboBox clientComboBox;
        private Button refreshButton;
        private DataGridView orderGrid;
        private DataGridViewTextBoxColumn productNameColumn;
        private DataGridViewTextBoxColumn manufacturerColumn;
        private DataGridViewTextBoxColumn sizeColumn;
        private DataGridViewTextBoxColumn quantityColumn;
        private DataGridViewTextBoxColumn stockColumn;
        private DataGridViewTextBoxColumn priceColumn;
        private DataGridViewTextBoxColumn amountColumn;
        private Label quantityLabel;
        private TextBox quantityTextBox;
        private Button changeQuantityButton;
        private Button removeButton;
        private Label totalLabel;
        private Label statusLabel;
        private Panel footerPanel;
        private Button backButton;
        private Button cancelOrderButton;
        private Button confirmButton;
    }
}
