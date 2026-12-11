using System;
using System.Windows.Forms;

namespace PpeOrdersIvanovo.Helpers
{
    internal static class UiMessages
    {
        public static void ShowDatabaseError(IWin32Window owner, Exception ex)
        {
            MessageBox.Show(
                owner,
                "Не удалось выполнить операцию с базой данных. Проверьте, запущен ли SQL Server и доступна ли база PpeOrdersIvanovo.\n\n" + ex.Message,
                "Ошибка работы с базой данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        public static void ShowWarning(IWin32Window owner, string message)
        {
            MessageBox.Show(owner, message, "Проверьте данные",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
