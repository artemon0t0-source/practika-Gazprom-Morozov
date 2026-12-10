using System.Drawing;
using System.Windows.Forms;

namespace PpeOrdersIvanovo
{
    partial class LoginForm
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
            titlePanel = new Panel();
            titleLabel = new Label();
            loginLabel = new Label();
            loginTextBox = new TextBox();
            hintLabel = new Label();
            signInButton = new Button();
            cancelButton = new Button();
            titlePanel.SuspendLayout();
            SuspendLayout();

            titlePanel.BackColor = Color.FromArgb(210, 246, 231);
            titlePanel.Controls.Add(titleLabel);
            titlePanel.Dock = DockStyle.Top;
            titlePanel.Location = new Point(0, 0);
            titlePanel.Name = "titlePanel";
            titlePanel.Size = new Size(440, 68);
            titlePanel.TabIndex = 0;

            titleLabel.Font = new Font("Calibri", 18F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(26, 54, 52);
            titleLabel.Location = new Point(20, 18);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(400, 36);
            titleLabel.Text = "Вход в систему";

            loginLabel.Font = new Font("Calibri", 10F, FontStyle.Bold);
            loginLabel.ForeColor = Color.FromArgb(26, 54, 52);
            loginLabel.Location = new Point(24, 92);
            loginLabel.Name = "loginLabel";
            loginLabel.Size = new Size(392, 22);
            loginLabel.Text = "Логин пользователя";

            loginTextBox.BackColor = Color.White;
            loginTextBox.BorderStyle = BorderStyle.FixedSingle;
            loginTextBox.ForeColor = Color.FromArgb(26, 54, 52);
            loginTextBox.Location = new Point(24, 117);
            loginTextBox.MaxLength = 40;
            loginTextBox.Name = "loginTextBox";
            loginTextBox.PlaceholderText = "Введите логин";
            loginTextBox.Size = new Size(392, 25);
            loginTextBox.TabIndex = 1;

            hintLabel.Font = new Font("Calibri", 10F);
            hintLabel.ForeColor = Color.FromArgb(65, 91, 87);
            hintLabel.Location = new Point(24, 150);
            hintLabel.Name = "hintLabel";
            hintLabel.Size = new Size(392, 30);
            hintLabel.Text = "Пароль не требуется. Используйте логин из базы.";

            signInButton.BackColor = Color.FromArgb(112, 178, 175);
            signInButton.FlatStyle = FlatStyle.Flat;
            signInButton.FlatAppearance.BorderColor = Color.FromArgb(90, 150, 147);
            signInButton.Font = new Font("Calibri", 11F, FontStyle.Bold);
            signInButton.ForeColor = Color.FromArgb(23, 59, 57);
            signInButton.Location = new Point(190, 190);
            signInButton.Name = "signInButton";
            signInButton.Size = new Size(108, 38);
            signInButton.TabIndex = 2;
            signInButton.Text = "Войти";
            signInButton.UseVisualStyleBackColor = false;
            signInButton.Click += signInButton_Click;

            cancelButton.BackColor = Color.White;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(112, 178, 175);
            cancelButton.ForeColor = Color.FromArgb(26, 54, 52);
            cancelButton.Location = new Point(308, 190);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(108, 38);
            cancelButton.TabIndex = 3;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = false;

            AcceptButton = signInButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = cancelButton;
            ClientSize = new Size(440, 250);
            Controls.Add(cancelButton);
            Controls.Add(signInButton);
            Controls.Add(hintLabel);
            Controls.Add(loginTextBox);
            Controls.Add(loginLabel);
            Controls.Add(titlePanel);
            Font = new Font("Calibri", 11F);
            ForeColor = Color.FromArgb(26, 54, 52);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Авторизация";
            titlePanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel titlePanel;
        private Label titleLabel;
        private Label loginLabel;
        private TextBox loginTextBox;
        private Label hintLabel;
        private Button signInButton;
        private Button cancelButton;
    }
}
