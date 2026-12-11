using System.Drawing;
using System.Windows.Forms;

namespace PpeOrdersIvanovo
{
    partial class Form1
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
            DataGridViewCellStyle gridCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle headerCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle numberCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle centeredCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle imageCellStyle = new DataGridViewCellStyle();
            headerPanel = new Panel();
            brandMarkLabel = new Label();
            titleLabel = new Label();
            companyLabel = new Label();
            accountLabel = new Label();
            authButton = new Button();
            filterPanel = new Panel();
            searchLabel = new Label();
            searchTextBox = new TextBox();
            categoryLabel = new Label();
            categoryComboBox = new ComboBox();
            sortLabel = new Label();
            sortComboBox = new ComboBox();
            refreshButton = new Button();
            orderActionsPanel = new Panel();
            openProductButton = new Button();
            orderButton = new Button();
            ordersListButton = new Button();
            orderHintLabel = new Label();
            catalogPanel = new Panel();
            catalogGrid = new DataGridView();
            imageColumn = new DataGridViewImageColumn();
            categoryColumn = new DataGridViewTextBoxColumn();
            nameColumn = new DataGridViewTextBoxColumn();
            manufacturerColumn = new DataGridViewTextBoxColumn();
            compositionColumn = new DataGridViewTextBoxColumn();
            priceColumn = new DataGridViewTextBoxColumn();
            discountColumn = new DataGridViewTextBoxColumn();
            stockColumn = new DataGridViewTextBoxColumn();
            footerPanel = new Panel();
            statusLabel = new Label();
            legendMarkLabel = new Label();
            legendLabel = new Label();
            headerPanel.SuspendLayout();
            filterPanel.SuspendLayout();
            orderActionsPanel.SuspendLayout();
            catalogPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)catalogGrid).BeginInit();
            footerPanel.SuspendLayout();
            SuspendLayout();

            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(brandMarkLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(companyLabel);
            headerPanel.Controls.Add(accountLabel);
            headerPanel.Controls.Add(authButton);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1140, 96);
            headerPanel.TabIndex = 0;

            brandMarkLabel.BackColor = Color.FromArgb(112, 178, 175);
            brandMarkLabel.ForeColor = Color.FromArgb(23, 59, 57);
            brandMarkLabel.Font = new Font("Calibri", 17F, FontStyle.Bold);
            brandMarkLabel.Location = new Point(20, 18);
            brandMarkLabel.Name = "brandMarkLabel";
            brandMarkLabel.Size = new Size(60, 60);
            brandMarkLabel.Text = "СИЗ";
            brandMarkLabel.TextAlign = ContentAlignment.MiddleCenter;

            titleLabel.Font = new Font("Calibri", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(26, 54, 52);
            titleLabel.Location = new Point(96, 14);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(376, 38);
            titleLabel.Text = "Каталог спецодежды и СИЗ";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;

            companyLabel.Font = new Font("Calibri", 11F);
            companyLabel.ForeColor = Color.FromArgb(65, 91, 87);
            companyLabel.Location = new Point(98, 53);
            companyLabel.Name = "companyLabel";
            companyLabel.Size = new Size(376, 30);
            companyLabel.Text = "ООО «Газпром межрегионгаз Иваново»";

            accountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            accountLabel.AutoEllipsis = true;
            accountLabel.Font = new Font("Calibri", 11F);
            accountLabel.ForeColor = Color.FromArgb(26, 54, 52);
            accountLabel.Location = new Point(600, 18);
            accountLabel.Name = "accountLabel";
            accountLabel.Size = new Size(350, 60);
            accountLabel.Text = "Гость\nВход для поиска и фильтрации";
            accountLabel.TextAlign = ContentAlignment.MiddleRight;

            authButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            authButton.BackColor = Color.FromArgb(112, 178, 175);
            authButton.FlatStyle = FlatStyle.Flat;
            authButton.FlatAppearance.BorderColor = Color.FromArgb(90, 150, 147);
            authButton.Font = new Font("Calibri", 11F, FontStyle.Bold);
            authButton.ForeColor = Color.FromArgb(23, 59, 57);
            authButton.Location = new Point(970, 29);
            authButton.Name = "authButton";
            authButton.Size = new Size(150, 38);
            authButton.TabIndex = 0;
            authButton.Text = "Войти";
            authButton.UseVisualStyleBackColor = false;
            authButton.Click += authButton_Click;

            filterPanel.BackColor = Color.FromArgb(210, 246, 231);
            filterPanel.Controls.Add(searchLabel);
            filterPanel.Controls.Add(searchTextBox);
            filterPanel.Controls.Add(categoryLabel);
            filterPanel.Controls.Add(categoryComboBox);
            filterPanel.Controls.Add(sortLabel);
            filterPanel.Controls.Add(sortComboBox);
            filterPanel.Controls.Add(refreshButton);
            filterPanel.Dock = DockStyle.Top;
            filterPanel.Location = new Point(0, 96);
            filterPanel.Name = "filterPanel";
            filterPanel.Size = new Size(1140, 80);
            filterPanel.TabIndex = 1;

            searchLabel.Font = new Font("Calibri", 10F, FontStyle.Bold);
            searchLabel.ForeColor = Color.FromArgb(26, 54, 52);
            searchLabel.Location = new Point(20, 10);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(330, 22);
            searchLabel.Text = "Поиск товаров";

            searchTextBox.BackColor = Color.White;
            searchTextBox.BorderStyle = BorderStyle.FixedSingle;
            searchTextBox.Enabled = false;
            searchTextBox.ForeColor = Color.FromArgb(26, 54, 52);
            searchTextBox.Location = new Point(20, 35);
            searchTextBox.MaxLength = 250;
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Наименование или описание";
            searchTextBox.Size = new Size(330, 25);
            searchTextBox.TabIndex = 0;
            searchTextBox.TextChanged += FiltersChanged;

            categoryLabel.Font = new Font("Calibri", 10F, FontStyle.Bold);
            categoryLabel.ForeColor = Color.FromArgb(26, 54, 52);
            categoryLabel.Location = new Point(370, 10);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(220, 22);
            categoryLabel.Text = "Категория";

            categoryComboBox.BackColor = Color.White;
            categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryComboBox.Enabled = false;
            categoryComboBox.FlatStyle = FlatStyle.Flat;
            categoryComboBox.ForeColor = Color.FromArgb(26, 54, 52);
            categoryComboBox.FormattingEnabled = true;
            categoryComboBox.Location = new Point(370, 33);
            categoryComboBox.Name = "categoryComboBox";
            categoryComboBox.Size = new Size(220, 26);
            categoryComboBox.TabIndex = 1;
            categoryComboBox.SelectedIndexChanged += FiltersChanged;

            sortLabel.Font = new Font("Calibri", 10F, FontStyle.Bold);
            sortLabel.ForeColor = Color.FromArgb(26, 54, 52);
            sortLabel.Location = new Point(610, 10);
            sortLabel.Name = "sortLabel";
            sortLabel.Size = new Size(220, 22);
            sortLabel.Text = "Сортировка по цене";

            sortComboBox.BackColor = Color.White;
            sortComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            sortComboBox.Enabled = false;
            sortComboBox.FlatStyle = FlatStyle.Flat;
            sortComboBox.ForeColor = Color.FromArgb(26, 54, 52);
            sortComboBox.FormattingEnabled = true;
            sortComboBox.Items.AddRange(new object[] { "Без сортировки", "По возрастанию", "По убыванию" });
            sortComboBox.Location = new Point(610, 33);
            sortComboBox.Name = "sortComboBox";
            sortComboBox.Size = new Size(220, 26);
            sortComboBox.TabIndex = 2;
            sortComboBox.SelectedIndexChanged += FiltersChanged;

            refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            refreshButton.BackColor = Color.White;
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            refreshButton.ForeColor = Color.FromArgb(26, 54, 52);
            refreshButton.Location = new Point(980, 27);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(140, 36);
            refreshButton.TabIndex = 3;
            refreshButton.Text = "Обновить";
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Click += refreshButton_Click;

            orderActionsPanel.BackColor = Color.White;
            orderActionsPanel.Controls.Add(openProductButton);
            orderActionsPanel.Controls.Add(orderButton);
            orderActionsPanel.Controls.Add(ordersListButton);
            orderActionsPanel.Controls.Add(orderHintLabel);
            orderActionsPanel.Dock = DockStyle.Top;
            orderActionsPanel.Location = new Point(0, 176);
            orderActionsPanel.Name = "orderActionsPanel";
            orderActionsPanel.Size = new Size(1140, 56);
            orderActionsPanel.TabIndex = 2;

            openProductButton.BackColor = Color.White;
            openProductButton.Enabled = false;
            openProductButton.FlatStyle = FlatStyle.Flat;
            openProductButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            openProductButton.ForeColor = Color.FromArgb(26, 54, 52);
            openProductButton.Location = new Point(20, 10);
            openProductButton.Name = "openProductButton";
            openProductButton.Size = new Size(180, 36);
            openProductButton.TabIndex = 0;
            openProductButton.Text = "Карточка товара";
            openProductButton.UseVisualStyleBackColor = false;
            openProductButton.Click += openProductButton_Click;

            orderButton.BackColor = Color.FromArgb(112, 178, 175);
            orderButton.Enabled = false;
            orderButton.FlatStyle = FlatStyle.Flat;
            orderButton.FlatAppearance.BorderColor = Color.FromArgb(90, 150, 147);
            orderButton.Font = new Font("Calibri", 11F, FontStyle.Bold);
            orderButton.ForeColor = Color.FromArgb(23, 59, 57);
            orderButton.Location = new Point(212, 10);
            orderButton.Name = "orderButton";
            orderButton.Size = new Size(170, 36);
            orderButton.TabIndex = 1;
            orderButton.Text = "Заказ (0)";
            orderButton.UseVisualStyleBackColor = false;
            orderButton.Click += orderButton_Click;

            ordersListButton.BackColor = Color.White;
            ordersListButton.Enabled = false;
            ordersListButton.FlatStyle = FlatStyle.Flat;
            ordersListButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            ordersListButton.ForeColor = Color.FromArgb(26, 54, 52);
            ordersListButton.Location = new Point(394, 10);
            ordersListButton.Name = "ordersListButton";
            ordersListButton.Size = new Size(170, 36);
            ordersListButton.TabIndex = 2;
            ordersListButton.Text = "Список заказов";
            ordersListButton.UseVisualStyleBackColor = false;
            ordersListButton.Click += ordersListButton_Click;

            orderHintLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            orderHintLabel.Font = new Font("Calibri", 10F);
            orderHintLabel.ForeColor = Color.FromArgb(65, 91, 87);
            orderHintLabel.Location = new Point(584, 10);
            orderHintLabel.Name = "orderHintLabel";
            orderHintLabel.Size = new Size(536, 36);
            orderHintLabel.Text = "Войдите в систему, чтобы формировать заказ.";
            orderHintLabel.TextAlign = ContentAlignment.MiddleLeft;

            catalogPanel.BackColor = Color.White;
            catalogPanel.Controls.Add(catalogGrid);
            catalogPanel.Dock = DockStyle.Fill;
            catalogPanel.Location = new Point(0, 232);
            catalogPanel.Name = "catalogPanel";
            catalogPanel.Padding = new Padding(20, 12, 20, 6);
            catalogPanel.Size = new Size(1140, 440);
            catalogPanel.TabIndex = 3;

            catalogGrid.AllowUserToAddRows = false;
            catalogGrid.AllowUserToDeleteRows = false;
            catalogGrid.AllowUserToOrderColumns = false;
            catalogGrid.AllowUserToResizeRows = false;
            catalogGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            catalogGrid.BackgroundColor = Color.White;
            catalogGrid.BorderStyle = BorderStyle.FixedSingle;
            catalogGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            catalogGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            headerCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerCellStyle.BackColor = Color.FromArgb(210, 246, 231);
            headerCellStyle.Font = new Font("Calibri", 10F, FontStyle.Bold);
            headerCellStyle.ForeColor = Color.FromArgb(26, 54, 52);
            headerCellStyle.SelectionBackColor = Color.FromArgb(210, 246, 231);
            headerCellStyle.SelectionForeColor = Color.FromArgb(26, 54, 52);
            headerCellStyle.WrapMode = DataGridViewTriState.True;
            catalogGrid.ColumnHeadersDefaultCellStyle = headerCellStyle;
            catalogGrid.ColumnHeadersHeight = 44;
            catalogGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            catalogGrid.Columns.AddRange(new DataGridViewColumn[] { imageColumn, categoryColumn, nameColumn, manufacturerColumn, compositionColumn, priceColumn, discountColumn, stockColumn });
            gridCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            gridCellStyle.BackColor = Color.White;
            gridCellStyle.Font = new Font("Calibri", 11F);
            gridCellStyle.ForeColor = Color.FromArgb(26, 54, 52);
            gridCellStyle.Padding = new Padding(6, 4, 6, 4);
            gridCellStyle.SelectionBackColor = Color.FromArgb(210, 246, 231);
            gridCellStyle.SelectionForeColor = Color.FromArgb(26, 54, 52);
            gridCellStyle.WrapMode = DataGridViewTriState.True;
            catalogGrid.DefaultCellStyle = gridCellStyle;
            catalogGrid.Dock = DockStyle.Fill;
            catalogGrid.EnableHeadersVisualStyles = false;
            catalogGrid.GridColor = Color.FromArgb(222, 234, 230);
            catalogGrid.Location = new Point(20, 12);
            catalogGrid.MultiSelect = false;
            catalogGrid.Name = "catalogGrid";
            catalogGrid.ReadOnly = true;
            catalogGrid.RowHeadersVisible = false;
            catalogGrid.RowTemplate.Height = 104;
            catalogGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            catalogGrid.Size = new Size(1100, 422);
            catalogGrid.TabIndex = 0;
            catalogGrid.CellDoubleClick += catalogGrid_CellDoubleClick;

            imageCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            imageCellStyle.NullValue = null;
            imageColumn.DefaultCellStyle = imageCellStyle;
            imageColumn.HeaderText = "Фото";
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            imageColumn.Name = "imageColumn";
            imageColumn.ReadOnly = true;
            imageColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            imageColumn.Width = 110;
            imageColumn.MinimumWidth = 110;

            categoryColumn.HeaderText = "Категория";
            categoryColumn.Name = "categoryColumn";
            categoryColumn.ReadOnly = true;
            categoryColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            categoryColumn.Width = 124;
            categoryColumn.MinimumWidth = 112;

            nameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            nameColumn.FillWeight = 52F;
            nameColumn.HeaderText = "Наименование";
            nameColumn.MinimumWidth = 150;
            nameColumn.Name = "nameColumn";
            nameColumn.ReadOnly = true;
            nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

            manufacturerColumn.HeaderText = "Производитель";
            manufacturerColumn.Name = "manufacturerColumn";
            manufacturerColumn.ReadOnly = true;
            manufacturerColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            manufacturerColumn.Width = 135;
            manufacturerColumn.MinimumWidth = 120;

            compositionColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            compositionColumn.FillWeight = 48F;
            compositionColumn.HeaderText = "Состав";
            compositionColumn.MinimumWidth = 160;
            compositionColumn.Name = "compositionColumn";
            compositionColumn.ReadOnly = true;
            compositionColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

            numberCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            numberCellStyle.WrapMode = DataGridViewTriState.False;
            priceColumn.DefaultCellStyle = numberCellStyle;
            priceColumn.HeaderText = "Цена, руб.";
            priceColumn.Name = "priceColumn";
            priceColumn.ReadOnly = true;
            priceColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            priceColumn.Width = 112;
            priceColumn.MinimumWidth = 100;

            centeredCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            discountColumn.DefaultCellStyle = centeredCellStyle;
            discountColumn.HeaderText = "Скидка";
            discountColumn.Name = "discountColumn";
            discountColumn.ReadOnly = true;
            discountColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            discountColumn.Width = 76;
            discountColumn.MinimumWidth = 72;

            stockColumn.HeaderText = "Остаток";
            stockColumn.Name = "stockColumn";
            stockColumn.ReadOnly = true;
            stockColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            stockColumn.Width = 84;
            stockColumn.MinimumWidth = 80;

            footerPanel.BackColor = Color.White;
            footerPanel.Controls.Add(statusLabel);
            footerPanel.Controls.Add(legendMarkLabel);
            footerPanel.Controls.Add(legendLabel);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Location = new Point(0, 672);
            footerPanel.Name = "footerPanel";
            footerPanel.Size = new Size(1140, 48);
            footerPanel.TabIndex = 4;

            statusLabel.Font = new Font("Calibri", 10F);
            statusLabel.ForeColor = Color.FromArgb(65, 91, 87);
            statusLabel.Location = new Point(20, 9);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(540, 30);
            statusLabel.Text = "Загрузка каталога…";
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;

            legendMarkLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            legendMarkLabel.BackColor = Color.FromArgb(255, 128, 128);
            legendMarkLabel.Location = new Point(809, 17);
            legendMarkLabel.Name = "legendMarkLabel";
            legendMarkLabel.Size = new Size(15, 15);

            legendLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            legendLabel.Font = new Font("Calibri", 10F);
            legendLabel.ForeColor = Color.FromArgb(65, 91, 87);
            legendLabel.Location = new Point(833, 9);
            legendLabel.Name = "legendLabel";
            legendLabel.Size = new Size(287, 30);
            legendLabel.Text = "Суммарный остаток — 3 ед. и менее";
            legendLabel.TextAlign = ContentAlignment.MiddleLeft;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1140, 720);
            Controls.Add(catalogPanel);
            Controls.Add(footerPanel);
            Controls.Add(orderActionsPanel);
            Controls.Add(filterPanel);
            Controls.Add(headerPanel);
            Font = new Font("Calibri", 11F);
            ForeColor = Color.FromArgb(26, 54, 52);
            MinimumSize = new Size(1060, 580);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Каталог спецодежды и СИЗ — ООО «Газпром межрегионгаз Иваново»";
            headerPanel.ResumeLayout(false);
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            orderActionsPanel.ResumeLayout(false);
            catalogPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)catalogGrid).EndInit();
            footerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel headerPanel;
        private Label brandMarkLabel;
        private Label titleLabel;
        private Label companyLabel;
        private Label accountLabel;
        private Button authButton;
        private Panel filterPanel;
        private Label searchLabel;
        private TextBox searchTextBox;
        private Label categoryLabel;
        private ComboBox categoryComboBox;
        private Label sortLabel;
        private ComboBox sortComboBox;
        private Button refreshButton;
        private Panel orderActionsPanel;
        private Button openProductButton;
        private Button orderButton;
        private Button ordersListButton;
        private Label orderHintLabel;
        private Panel catalogPanel;
        private DataGridView catalogGrid;
        private DataGridViewImageColumn imageColumn;
        private DataGridViewTextBoxColumn categoryColumn;
        private DataGridViewTextBoxColumn nameColumn;
        private DataGridViewTextBoxColumn manufacturerColumn;
        private DataGridViewTextBoxColumn compositionColumn;
        private DataGridViewTextBoxColumn priceColumn;
        private DataGridViewTextBoxColumn discountColumn;
        private DataGridViewTextBoxColumn stockColumn;
        private Panel footerPanel;
        private Label statusLabel;
        private Label legendMarkLabel;
        private Label legendLabel;
    }
}
