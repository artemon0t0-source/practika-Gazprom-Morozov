using System.Data;
using Microsoft.Data.SqlClient;
using PpeOrdersIvanovo.Models;

namespace PpeOrdersIvanovo.DataAccess
{
    internal static class UserRepository
    {
        public static UserAccount? FindByLogin(string login)
        {
            const string sql = @"SELECT u.UserId, u.LastName, u.FirstName,
                                        u.MiddleName, u.RoleId, r.RoleName
                                 FROM dbo.Users AS u
                                 INNER JOIN dbo.Roles AS r ON u.RoleId = r.RoleId
                                 WHERE u.Login = @Login;";

            using (SqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@Login", SqlDbType.NVarChar, 40).Value = login;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        UserAccount user = new UserAccount();
                        user.UserId = reader.GetInt32(0);
                        user.LastName = reader.GetString(1);
                        user.FirstName = reader.GetString(2);

                        if (!reader.IsDBNull(3))
                            user.MiddleName = reader.GetString(3);

                        user.RoleId = reader.GetInt32(4);
                        user.RoleName = reader.GetString(5);
                        return user;
                    }
                }
            }
        }
    }
}
