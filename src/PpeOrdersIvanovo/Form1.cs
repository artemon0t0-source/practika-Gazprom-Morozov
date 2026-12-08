using System;
using System.Windows.Forms;
using PpeOrdersIvanovo.DataAccess;

namespace PpeOrdersIvanovo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            try
            {
                int productCount = Database.GetProductCount();

                MessageBox.Show(
                    this,
                    "Подключение к базе данных успешно.\nМоделей товаров: " + productCount,
                    "Подключение к SQL Server",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Не удалось прочитать каталог из базы данных.\nПроверьте, запущен ли SQL Server и существует ли база PpeOrdersIvanovo.\n\n" + ex.Message,
                    "Ошибка подключения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
