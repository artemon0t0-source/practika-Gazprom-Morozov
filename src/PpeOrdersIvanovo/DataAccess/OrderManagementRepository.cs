using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using PpeOrdersIvanovo.Models;

namespace PpeOrdersIvanovo.DataAccess
{
    internal static class OrderManagementRepository
    {
        public static bool CanManageOrders(UserAccount? user)
        {
            return user != null && user.UserId > 0 &&
                (user.RoleId == 1 || user.RoleId == 2);
        }

        public static bool CanEditOrder(UserAccount? user)
        {
            return user != null && CanManageOrders(user) && user.RoleId == 1;
        }

        private static void CheckManagerAccess(UserAccount user)
        {
            if (!CanManageOrders(user))
                throw new InvalidOperationException("Управлять заказами может только менеджер или администратор.");
        }

        private static void CheckAdministratorAccess(UserAccount user)
        {
            if (!CanEditOrder(user))
                throw new InvalidOperationException("Изменять дату и состав заказа может только администратор.");
        }

        public static List<OrderSummary> GetOrders(UserAccount user)
        {
            CheckManagerAccess(user);

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                return ReadOrders(connection, null, 0);
            }
        }

        public static OrderDetails? GetOrderDetails(UserAccount user, int orderId)
        {
            CheckManagerAccess(user);

            if (orderId <= 0)
                throw new InvalidOperationException("Выберите заказ.");

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                // Заголовок, сумма и позиции читаются в одной транзакции.
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    List<OrderSummary> orders = ReadOrders(connection, transaction, orderId);
                    OrderDetails? details = null;

                    if (orders.Count > 0)
                    {
                        List<SavedOrderItem> items = ReadOrderItems(connection, transaction, orderId);
                        details = new OrderDetails(orders[0], items);
                    }

                    transaction.Commit();
                    return details;
                }
            }
        }

        private static List<OrderSummary> ReadOrders(SqlConnection connection,
            SqlTransaction? transaction, int orderId)
        {
            const string sql = @"
                SELECT o.OrderId, o.OrderDate, c.LastName, c.FirstName, c.MiddleName,
                       COUNT(oi.OrderItemId) AS LineCount,
                       COALESCE(SUM(oi.UnitPrice * oi.Quantity), 0) AS OrderTotal
                FROM dbo.Orders AS o
                INNER JOIN dbo.Clients AS c ON c.ClientId = o.ClientId
                LEFT JOIN dbo.OrderItems AS oi ON oi.OrderId = o.OrderId
                WHERE (@OrderId = 0 OR o.OrderId = @OrderId)
                GROUP BY o.OrderId, o.OrderDate, c.LastName, c.FirstName, c.MiddleName
                ORDER BY o.OrderDate DESC, o.OrderId DESC;";

            List<OrderSummary> orders = new List<OrderSummary>();

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Transaction = transaction;
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        OrderSummary order = new OrderSummary();
                        order.OrderId = reader.GetInt32(0);
                        order.OrderDate = reader.GetDateTime(1);
                        order.ClientFullName = (reader.GetString(2) + " " + reader.GetString(3) +
                            " " + (reader.IsDBNull(4) ? string.Empty : reader.GetString(4))).Trim();
                        order.LineCount = reader.GetInt32(5);
                        order.Total = reader.GetDecimal(6);
                        orders.Add(order);
                    }
                }
            }

            return orders;
        }

        private static List<SavedOrderItem> ReadOrderItems(SqlConnection connection,
            SqlTransaction transaction, int orderId)
        {
            const string sql = @"
                SELECT oi.OrderItemId, oi.ProductItemId, p.ProductName, p.Manufacturer,
                       s.SizeValue, oi.Quantity, oi.UnitPrice
                FROM dbo.OrderItems AS oi
                INNER JOIN dbo.ProductItems AS pi ON pi.ProductItemId = oi.ProductItemId
                INNER JOIN dbo.Products AS p ON p.ProductId = pi.ProductId
                INNER JOIN dbo.Sizes AS s ON s.SizeId = pi.SizeId
                WHERE oi.OrderId = @OrderId
                ORDER BY pi.ProductItemId;";

            List<SavedOrderItem> items = new List<SavedOrderItem>();

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SavedOrderItem item = new SavedOrderItem();
                        item.OrderItemId = reader.GetInt32(0);
                        item.ProductItemId = reader.GetInt32(1);
                        item.ProductName = reader.GetString(2);
                        item.Manufacturer = reader.GetString(3);
                        item.SizeValue = reader.GetString(4);
                        item.Quantity = reader.GetInt32(5);
                        item.UnitPrice = reader.GetDecimal(6);
                        items.Add(item);
                    }
                }
            }

            return items;
        }

        public static void ChangeOrderDate(UserAccount user, int orderId, DateTime orderDate)
        {
            CheckAdministratorAccess(user);

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                // Дата влияет на текущую скидку, но не меняет цены сохранённых позиций.
                const string sql = @"
                    UPDATE dbo.Orders
                    SET OrderDate = @OrderDate
                    OUTPUT INSERTED.OrderId
                    WHERE OrderId = @OrderId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@OrderDate", SqlDbType.Date).Value = orderDate.Date;
                    command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

                    if (command.ExecuteScalar() == null)
                        throw new InvalidOperationException("Заказ уже отсутствует. Обновите список.");
                }
            }
        }

        public static void DeleteOrder(UserAccount user, int orderId)
        {
            CheckManagerAccess(user);

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        LockOrder(connection, transaction, orderId);
                        List<SavedOrderItem> items = ReadOrderItems(connection, transaction, orderId);

                        foreach (SavedOrderItem item in items)
                            RestoreStock(connection, transaction, item);

                        const string deleteItemsSql = "DELETE FROM dbo.OrderItems WHERE OrderId = @OrderId;";
                        using (SqlCommand command = new SqlCommand(deleteItemsSql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            if (command.ExecuteNonQuery() != items.Count)
                                throw new InvalidOperationException("Состав заказа изменился. Обновите данные.");
                        }

                        const string deleteOrderSql = "DELETE FROM dbo.Orders WHERE OrderId = @OrderId;";
                        using (SqlCommand command = new SqlCommand(deleteOrderSql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            if (command.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("Заказ уже отсутствует. Обновите список.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        Rollback(transaction);
                        throw;
                    }
                }
            }
        }

        public static void DeleteOrderItem(UserAccount user, int orderId, int orderItemId)
        {
            CheckAdministratorAccess(user);

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        LockOrder(connection, transaction, orderId);
                        List<SavedOrderItem> items = ReadOrderItems(connection, transaction, orderId);
                        SavedOrderItem? selected = null;

                        foreach (SavedOrderItem item in items)
                        {
                            if (item.OrderItemId == orderItemId)
                            {
                                selected = item;
                                break;
                            }
                        }

                        if (selected == null)
                            throw new InvalidOperationException("Позиция уже отсутствует в заказе.");

                        // Не создаём пустой заказ. Для отмены всей покупки есть удаление заказа.
                        if (items.Count <= 1)
                            throw new InvalidOperationException(
                                "Последнюю позицию удалить нельзя. Для отмены покупки удалите заказ целиком.");

                        RestoreStock(connection, transaction, selected);

                        const string sql = @"
                            DELETE FROM dbo.OrderItems
                            WHERE OrderId = @OrderId AND OrderItemId = @OrderItemId;";

                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            command.Parameters.Add("@OrderItemId", SqlDbType.Int).Value = orderItemId;

                            if (command.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("Позиция уже отсутствует. Обновите данные.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        Rollback(transaction);
                        throw;
                    }
                }
            }
        }

        private static void LockOrder(SqlConnection connection, SqlTransaction transaction, int orderId)
        {
            // Два сотрудника не смогут одновременно восстановить остатки одного заказа.
            const string sql = @"
                SELECT OrderId FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK)
                WHERE OrderId = @OrderId;";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

                if (command.ExecuteScalar() == null)
                    throw new InvalidOperationException("Заказ уже отсутствует. Обновите список.");
            }
        }

        private static void RestoreStock(SqlConnection connection, SqlTransaction transaction, SavedOrderItem item)
        {
            const string sql = @"
                UPDATE dbo.ProductItems
                SET Quantity = Quantity + @Quantity
                OUTPUT INSERTED.ProductItemId
                WHERE ProductItemId = @ProductItemId
                  AND Quantity <= 2147483647 - @Quantity;";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@ProductItemId", SqlDbType.Int).Value = item.ProductItemId;
                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;

                if (command.ExecuteScalar() == null)
                    throw new InvalidOperationException(
                        "Не удалось восстановить остаток товара «" + item.ProductName +
                        "», размер " + item.SizeValue + ". Изменения отменены.");
            }
        }

        private static void Rollback(SqlTransaction transaction)
        {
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
        }
    }
}
