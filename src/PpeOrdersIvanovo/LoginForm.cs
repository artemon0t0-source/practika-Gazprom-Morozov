using System;
using System.Windows.Forms;
using PpeOrdersIvanovo.DataAccess;
using PpeOrdersIvanovo.Helpers;
using PpeOrdersIvanovo.Models;

namespace PpeOrdersIvanovo
{
    public partial class LoginForm : Form
    {
        internal UserAccount? SignedInUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void signInButton_Click(object? sender, EventArgs e)
        {
            string login = loginTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show(this, "Введите логин пользователя.", "Вход в систему",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loginTextBox.Focus();
                return;
            }

            try
            {
                UserAccount? user = UserRepository.FindByLogin(login);

                if (user == null)
                {
                    MessageBox.Show(this, "Логин не найден. Проверьте написание и повторите вход.",
                        "Вход не выполнен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    loginTextBox.Focus();
                    loginTextBox.SelectAll();
                    return;
                }

                if (user.RoleId < 1 || user.RoleId > 3)
                {
                    MessageBox.Show(this, "Роль пользователя не распознана. Обратитесь к администратору.",
                        "Вход не выполнен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SignedInUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                UiMessages.ShowDatabaseError(this, ex);
            }
        }
    }
}
