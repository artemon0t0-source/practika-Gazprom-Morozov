using System;
using Microsoft.Data.SqlClient;
using PpeOrdersIvanovo.Config;

namespace PpeOrdersIvanovo.DataAccess
{
    internal static class Database
    {
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(AppSettings.ConnectionString);
        }

        public static int GetProductCount()
        {
            using (SqlConnection connection = CreateConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM dbo.Products;", connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
    }
}
