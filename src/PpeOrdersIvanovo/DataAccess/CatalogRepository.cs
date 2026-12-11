using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using PpeOrdersIvanovo.Models;

namespace PpeOrdersIvanovo.DataAccess
{
    internal static class CatalogRepository
    {
        public static List<CatalogCategory> GetCategories()
        {
            List<CatalogCategory> categories = new List<CatalogCategory>();

            const string sql = @"SELECT CategoryId, CategoryName
                                 FROM dbo.Categories
                                 ORDER BY CategoryName;";

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CatalogCategory category = new CatalogCategory();
                        category.CategoryId = reader.GetInt32(0);
                        category.CategoryName = reader.GetString(1);
                        categories.Add(category);
                    }
                }
            }

            return categories;
        }

        public static List<CatalogProduct> GetProducts(string search, int categoryId)
        {
            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                return ReadProducts(connection, null, search, categoryId, 0, null);
            }
        }

        public static CatalogProduct? GetProduct(int productId)
        {
            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                return GetProduct(connection, null, productId, null);
            }
        }

        internal static CatalogProduct? GetProduct(SqlConnection connection, SqlTransaction? transaction,
            int productId, DateTime? calculationDate)
        {
            if (productId <= 0)
                return null;

            List<CatalogProduct> products = ReadProducts(connection, transaction,
                string.Empty, 0, productId, calculationDate);
            return products.Count == 0 ? null : products[0];
        }

        private static List<CatalogProduct> ReadProducts(SqlConnection connection, SqlTransaction? transaction,
            string search, int categoryId, int productId, DateTime? calculationDate)
        {
            List<CatalogProduct> products = new List<CatalogProduct>();

            const string sql = @"
                DECLARE @Today date = COALESCE(@CalculationDate, CONVERT(date, GETDATE()));
                DECLARE @MonthStart date = DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1);
                DECLARE @PreviousMonth date = DATEADD(month, -1, @MonthStart);

                SELECT p.ProductId,
                       c.CategoryId,
                       c.CategoryName,
                       p.ProductName,
                       p.Manufacturer,
                       p.Composition,
                       p.Description,
                       p.ImageData,
                       p.Price,
                       COALESCE(stock.TotalStock, CONVERT(bigint, 0)) AS TotalStock,
                       CASE WHEN NOT EXISTS
                       (
                           SELECT 1
                           FROM dbo.OrderItems AS oi
                           INNER JOIN dbo.Orders AS o ON oi.OrderId = o.OrderId
                           INNER JOIN dbo.ProductItems AS orderedItem
                               ON oi.ProductItemId = orderedItem.ProductItemId
                           WHERE orderedItem.ProductId = p.ProductId
                             AND o.OrderDate >= @PreviousMonth
                             AND o.OrderDate < @MonthStart
                       ) THEN 25 ELSE 0 END AS DiscountPercent
                FROM dbo.Products AS p
                INNER JOIN dbo.Subcategories AS s ON p.SubcategoryId = s.SubcategoryId
                INNER JOIN dbo.Categories AS c ON s.CategoryId = c.CategoryId
                LEFT JOIN
                (
                    SELECT ProductId, SUM(CONVERT(bigint, Quantity)) AS TotalStock
                    FROM dbo.ProductItems
                    GROUP BY ProductId
                ) AS stock ON p.ProductId = stock.ProductId
                WHERE (@ProductId = 0 OR p.ProductId = @ProductId)
                  AND (@CategoryId = 0 OR c.CategoryId = @CategoryId)
                  AND (@Search = N''
                       OR CHARINDEX(@Search, p.ProductName COLLATE Cyrillic_General_100_CI_AS) > 0
                       OR CHARINDEX(@Search, p.Description COLLATE Cyrillic_General_100_CI_AS) > 0)
                ORDER BY p.ProductId;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Transaction = transaction;
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 250).Value = search;
                command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId;
                command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                command.Parameters.Add("@CalculationDate", SqlDbType.Date).Value =
                    calculationDate.HasValue ? (object)calculationDate.Value.Date : DBNull.Value;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CatalogProduct product = new CatalogProduct();
                        product.ProductId = reader.GetInt32(0);
                        product.CategoryId = reader.GetInt32(1);
                        product.CategoryName = reader.GetString(2);
                        product.ProductName = reader.GetString(3);
                        product.Manufacturer = reader.GetString(4);
                        product.Composition = reader.GetString(5);
                        product.Description = reader.GetString(6);

                        if (!reader.IsDBNull(7))
                            product.ImageData = reader.GetFieldValue<byte[]>(7);

                        product.BasePrice = reader.GetDecimal(8);
                        product.TotalStock = reader.GetInt64(9);
                        product.DiscountPercent = reader.GetInt32(10);
                        products.Add(product);
                    }
                }
            }

            return products;
        }

        public static List<ProductSize> GetProductSizes(int productId)
        {
            List<ProductSize> sizes = new List<ProductSize>();

            const string sql = @"
                SELECT pi.ProductItemId, pi.ProductId, s.SizeValue, pi.Quantity
                FROM dbo.ProductItems AS pi
                INNER JOIN dbo.Sizes AS s ON pi.SizeId = s.SizeId
                WHERE (@ProductId = 0 OR pi.ProductId = @ProductId)
                ORDER BY pi.ProductId, s.SizeId;";

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProductSize size = new ProductSize();
                            size.ProductItemId = reader.GetInt32(0);
                            size.ProductId = reader.GetInt32(1);
                            size.SizeValue = reader.GetString(2);
                            size.StockQuantity = reader.GetInt32(3);
                            sizes.Add(size);
                        }
                    }
                }
            }

            return sizes;
        }
    }
}
