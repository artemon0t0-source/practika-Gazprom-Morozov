using System.Drawing;
using System.Windows.Forms;

namespace PpeOrdersIvanovo
{
    partial class OrdersListForm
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
            addOrderButton = new Button();
            detailsButton = new Button();
            deleteOrderButton = new Button();
            refreshButton = new Button();
            ordersGrid = new DataGridView();
            numberColumn = new DataGridViewTextBoxColumn();
            dateColumn = new DataGridViewTextBoxColumn();
            clientColumn = new DataGridViewTextBoxColumn();
            countColumn = new DataGridViewTextBoxColumn();
            totalColumn = new DataGridViewTextBoxColumn();
            statusLabel = new Label();
            footerPanel = new Panel();
            footerHintLabel = new Label();
            closeButton = new Button();
            headerPanel.SuspendLayout();
            footerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ordersGrid).BeginInit();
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
            titleLabel.Text = "Заказы клиентов";
            titleLabel.Font = new Font("Calibri", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(26, 54, 52);
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            titleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Location = new Point(20, 45);
            subtitleLabel.Size = new Size(1020, 22);
            subtitleLabel.Text = "Менеджер / администратор";
            subtitleLabel.Font = new Font("Calibri", 11F);
            subtitleLabel.ForeColor = Color.FromArgb(65, 91, 87);
            subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            subtitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            addOrderButton.Name = "addOrderButton";
            addOrderButton.Location = new Point(20, 90);
            addOrderButton.Size = new Size(176, 38);
            addOrderButton.Text = "Добавить заказ";
            addOrderButton.BackColor = Color.FromArgb(112, 178, 175);
            addOrderButton.ForeColor = Color.FromArgb(23, 59, 57);
            addOrderButton.Font = new Font("Calibri", 11F, FontStyle.Bold);
            addOrderButton.FlatStyle = FlatStyle.Flat;
            addOrderButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            addOrderButton.UseVisualStyleBackColor = false;
            addOrderButton.Enabled = false;
            addOrderButton.TabIndex = 1;
            addOrderButton.Click += addOrderButton_Click;

            detailsButton.Name = "detailsButton";
            detailsButton.Location = new Point(208, 90);
            detailsButton.Size = new Size(160, 38);
            detailsButton.Text = "Открыть заказ";
            detailsButton.BackColor = Color.White;
            detailsButton.ForeColor = Color.FromArgb(26, 54, 52);
            detailsButton.Font = new Font("Calibri", 11F);
            detailsButton.FlatStyle = FlatStyle.Flat;
            detailsButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            detailsButton.UseVisualStyleBackColor = false;
            detailsButton.Enabled = false;
            detailsButton.TabIndex = 2;
            detailsButton.Click += detailsButton_Click;

            deleteOrderButton.Name = "deleteOrderButton";
            deleteOrderButton.Location = new Point(380, 90);
            deleteOrderButton.Size = new Size(168, 38);
            deleteOrderButton.Text = "Удалить заказ";
            deleteOrderButton.BackColor = Color.White;
            deleteOrderButton.ForeColor = Color.FromArgb(26, 54, 52);
            deleteOrderButton.Font = new Font("Calibri", 11F);
            deleteOrderButton.FlatStyle = FlatStyle.Flat;
            deleteOrderButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            deleteOrderButton.UseVisualStyleBackColor = false;
            deleteOrderButton.Enabled = false;
            deleteOrderButton.TabIndex = 3;
            deleteOrderButton.Click += deleteOrderButton_Click;

            refreshButton.Name = "refreshButton";
            refreshButton.Location = new Point(840, 90);
            refreshButton.Size = new Size(200, 38);
            refreshButton.Text = "Обновить";
            refreshButton.BackColor = Color.White;
            refreshButton.ForeColor = Color.FromArgb(26, 54, 52);
            refreshButton.Font = new Font("Calibri", 11F);
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Enabled = true;
            refreshButton.TabIndex = 4;
            refreshButton.Click += refreshButton_Click;
            refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            ordersGrid.Name = "ordersGrid";
            ordersGrid.Location = new Point(20, 142);
            ordersGrid.Size = new Size(1020, 391);
            ordersGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ordersGrid.AllowUserToAddRows = false;
            ordersGrid.AllowUserToDeleteRows = false;
            ordersGrid.AllowUserToResizeRows = false;
            ordersGrid.AllowUserToOrderColumns = false;
            ordersGrid.BackgroundColor = Color.White;
            ordersGrid.BorderStyle = BorderStyle.FixedSingle;
            ordersGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ordersGrid.GridColor = Color.FromArgb(222, 234, 230);
            ordersGrid.EnableHeadersVisualStyles = false;
            ordersGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            ordersGrid.DefaultCellStyle = rowStyle;
            ordersGrid.ColumnHeadersHeight = 44;
            ordersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ordersGrid.RowTemplate.Height = 46;
            ordersGrid.ReadOnly = true;
            ordersGrid.MultiSelect = false;
            ordersGrid.RowHeadersVisible = false;
            ordersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ordersGrid.TabIndex = 5;
            ordersGrid.SelectionChanged += ordersGrid_SelectionChanged;
            ordersGrid.CellDoubleClick += ordersGrid_CellDoubleClick;

            numberColumn.Name = "numberColumn";
            numberColumn.HeaderText = "№ заказа";
            numberColumn.ReadOnly = true;
            numberColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            numberColumn.Width = 85;
            numberColumn.MinimumWidth = 85;
            numberColumn.DefaultCellStyle = centerStyle;

            dateColumn.Name = "dateColumn";
            dateColumn.HeaderText = "Дата заказа";
            dateColumn.ReadOnly = true;
            dateColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            dateColumn.Width = 125;
            dateColumn.MinimumWidth = 125;
            dateColumn.DefaultCellStyle = centerStyle;

            clientColumn.Name = "clientColumn";
            clientColumn.HeaderText = "ФИО клиента";
            clientColumn.ReadOnly = true;
            clientColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            clientColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            clientColumn.MinimumWidth = 210;

            countColumn.Name = "countColumn";
            countColumn.HeaderText = "Позиций";
            countColumn.ReadOnly = true;
            countColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            countColumn.Width = 115;
            countColumn.MinimumWidth = 115;
            countColumn.DefaultCellStyle = centerStyle;

            totalColumn.Name = "totalColumn";
            totalColumn.HeaderText = "Сумма, руб.";
            totalColumn.ReadOnly = true;
            totalColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            totalColumn.Width = 152;
            totalColumn.MinimumWidth = 152;
            totalColumn.DefaultCellStyle = numberStyle;

            statusLabel.Name = "statusLabel";
            statusLabel.Location = new Point(20, 543);
            statusLabel.Size = new Size(1020, 32);
            statusLabel.Text = "Загрузка списка заказов...";
            statusLabel.Font = new Font("Calibri", 11F);
            statusLabel.ForeColor = Color.FromArgb(65, 91, 87);
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            footerPanel.Name = "footerPanel";
            footerPanel.Location = new Point(0, 590);
            footerPanel.Size = new Size(1060, 60);
            footerPanel.BackColor = Color.FromArgb(210, 246, 231);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.TabIndex = 6;

            footerHintLabel.Name = "footerHintLabel";
            footerHintLabel.Location = new Point(20, 10);
            footerHintLabel.Size = new Size(840, 40);
            footerHintLabel.Text = "При удалении заказа остатки его товаров возвращаются на склад.";
            footerHintLabel.Font = new Font("Calibri", 11F);
            footerHintLabel.ForeColor = Color.FromArgb(65, 91, 87);
            footerHintLabel.TextAlign = ContentAlignment.MiddleLeft;
            footerHintLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            closeButton.Name = "closeButton";
            closeButton.Location = new Point(880, 11);
            closeButton.Size = new Size(160, 38);
            closeButton.Text = "В каталог";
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
            headerPanel.Controls.Add(subtitleLabel);
            ordersGrid.Columns.AddRange(new DataGridViewColumn[] { numberColumn, dateColumn, clientColumn, countColumn, totalColumn });
            footerPanel.Controls.Add(footerHintLabel);
            footerPanel.Controls.Add(closeButton);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1060, 650);
            Font = new Font("Calibri", 11F);
            ForeColor = Color.FromArgb(26, 54, 52);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            Name = "OrdersListForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Заказы клиентов";
            MinimumSize = new Size(920, 550);
            CancelButton = closeButton;
            Controls.Add(footerPanel);
            Controls.Add(statusLabel);
            Controls.Add(ordersGrid);
            Controls.Add(refreshButton);
            Controls.Add(deleteOrderButton);
            Controls.Add(detailsButton);
            Controls.Add(addOrderButton);
            Controls.Add(headerPanel);
            ((System.ComponentModel.ISupportInitialize)ordersGrid).EndInit();
            headerPanel.ResumeLayout(false);
            footerPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel headerPanel;
        private Label titleLabel;
        private Label subtitleLabel;
        private Button addOrderButton;
        private Button detailsButton;
        private Button deleteOrderButton;
        private Button refreshButton;
        private DataGridView ordersGrid;
        private DataGridViewTextBoxColumn numberColumn;
        private DataGridViewTextBoxColumn dateColumn;
        private DataGridViewTextBoxColumn clientColumn;
        private DataGridViewTextBoxColumn countColumn;
        private DataGridViewTextBoxColumn totalColumn;
        private Label statusLabel;
        private Panel footerPanel;
        private Label footerHintLabel;
        private Button closeButton;
    }
}
