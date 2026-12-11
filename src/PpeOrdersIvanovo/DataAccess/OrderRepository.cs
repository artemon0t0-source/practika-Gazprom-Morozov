using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using PpeOrdersIvanovo.Models;

namespace PpeOrdersIvanovo.DataAccess
{
    internal static class OrderRepository
    {
        public static List<ClientEntry> GetClients()
        {
            List<ClientEntry> clients = new List<ClientEntry>();

            const string sql = @"SELECT ClientId, LastName, FirstName, MiddleName
                                 FROM dbo.Clients
                                 ORDER BY LastName, FirstName, MiddleName, ClientId;";

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ClientEntry client = new ClientEntry();
                        client.ClientId = reader.GetInt32(0);
                        client.LastName = reader.GetString(1);
                        client.FirstName = reader.GetString(2);

                        if (!reader.IsDBNull(3))
                            client.MiddleName = reader.GetString(3);

                        clients.Add(client);
                    }
                }
            }

            return clients;
        }

        public static int CreateOrder(UserAccount user, int clientId, IReadOnlyList<OrderDraftItem> items)
        {
            ValidateOrder(user, clientId, items);

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        DateTime orderDate = GetOrderDate(connection, transaction);
                        CheckClient(connection, transaction, clientId);

                        // Проверяем фактическую цену на одну и ту же дату до записи заказа.
                        foreach (OrderDraftItem item in items)
                        {
                            CatalogProduct? product = CatalogRepository.GetProduct(
                                connection, transaction, item.ProductId, orderDate);

                            if (product == null)
                                throw new InvalidOperationException("Модель отсутствует в базе. Обновите формируемый заказ.");

                            if (product.FinalPrice != item.UnitPrice)
                                throw new InvalidOperationException("Цена модели «" + item.ProductName +
                                    "» изменилась. Нажмите «Обновить данные» и проверьте итоговую сумму.");
                        }

                        int orderId = InsertOrder(connection, transaction, clientId, orderDate);

                        foreach (OrderDraftItem item in items)
                        {
                            DecreaseStock(connection, transaction, item);
                            InsertOrderItem(connection, transaction, orderId, item);
                        }

                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        // Не оставляем частично записанный заказ или списанные остатки.
                        try
                        {
                            if (transaction.Connection != null)
                                transaction.Rollback();
                        }
                        catch (SqlException)
                        {
                        }
                        catch (InvalidOperationException)
                        {
                        }

                        throw;
                    }
                }
            }
        }

        private static void ValidateOrder(UserAccount user, int clientId, IReadOnlyList<OrderDraftItem> items)
        {
            if (user == null || user.UserId <= 0 || user.RoleId < 1 || user.RoleId > 3)
                throw new InvalidOperationException("Для оформления заказа необходимо войти в систему.");

            if (clientId <= 0)
                throw new InvalidOperationException("Выберите клиента из списка.");

            if (items.Count == 0)
                throw new InvalidOperationException("Нельзя оформить пустой заказ. Добавьте хотя бы одну позицию.");

            HashSet<int> positionIds = new HashSet<int>();

            foreach (OrderDraftItem item in items)
            {
                if (item.ProductItemId <= 0 || item.ProductId <= 0 ||
                    item.Quantity <= 0 || item.UnitPrice < 0m)
                    throw new InvalidOperationException("В заказе есть некорректная позиция. Проверьте количество и цену.");

                if (!positionIds.Add(item.ProductItemId))
                    throw new InvalidOperationException("В заказе обнаружены повторяющиеся позиции.");
            }
        }

        private static DateTime GetOrderDate(SqlConnection connection, SqlTransaction transaction)
        {
            const string sql = "SELECT CONVERT(date, GETDATE());";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                return Convert.ToDateTime(command.ExecuteScalar()).Date;
            }
        }

        private static void CheckClient(SqlConnection connection, SqlTransaction transaction, int clientId)
        {
            const string sql = "SELECT ClientId FROM dbo.Clients WHERE ClientId = @ClientId;";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@ClientId", SqlDbType.Int).Value = clientId;

                if (command.ExecuteScalar() == null)
                    throw new InvalidOperationException("Клиент не найден. Обновите список клиентов.");
            }
        }

        private static int InsertOrder(SqlConnection connection, SqlTransaction transaction,
            int clientId, DateTime orderDate)
        {
            const string sql = @"
                INSERT INTO dbo.Orders (OrderDate, ClientId)
                OUTPUT INSERTED.OrderId
                VALUES (@OrderDate, @ClientId);";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@OrderDate", SqlDbType.Date).Value = orderDate;
                command.Parameters.Add("@ClientId", SqlDbType.Int).Value = clientId;

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void DecreaseStock(SqlConnection connection, SqlTransaction transaction, OrderDraftItem item)
        {
            const string sql = @"
                UPDATE dbo.ProductItems
                SET Quantity = Quantity - @Quantity
                OUTPUT INSERTED.ProductItemId
                WHERE ProductItemId = @ProductItemId
                  AND ProductId = @ProductId
                  AND Quantity >= @Quantity;";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                command.Parameters.Add("@ProductItemId", SqlDbType.Int).Value = item.ProductItemId;
                command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;

                if (command.ExecuteScalar() == null)
                    throw new InvalidOperationException("Недостаточно товара: " + item.ProductName +
                        ", размер " + item.SizeValue + ". Обновите данные и уменьшите количество.");
            }
        }

        private static void InsertOrderItem(SqlConnection connection, SqlTransaction transaction,
            int orderId, OrderDraftItem item)
        {
            const string sql = @"
                INSERT INTO dbo.OrderItems (OrderId, ProductItemId, Quantity, UnitPrice)
                VALUES (@OrderId, @ProductItemId, @Quantity, @UnitPrice);";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                command.Parameters.Add("@ProductItemId", SqlDbType.Int).Value = item.ProductItemId;
                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;

                SqlParameter price = command.Parameters.Add("@UnitPrice", SqlDbType.Decimal);
                price.Precision = 18;
                price.Scale = 2;
                price.Value = item.UnitPrice;

                command.ExecuteNonQuery();
            }
        }
    }
}
