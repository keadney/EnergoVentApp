using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace EnergoVentApp
{
    public static class UserManager
    {
        public static int CurrentUserId { get; private set; }
        public static string CurrentUserRole { get; private set; }
        public static string CurrentUserFullName { get; private set; }
        public static bool IsAuthenticated { get; private set; }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        public static bool Login(string login, string password)
        {
            string hash = HashPassword(password);
            string query = "SELECT UserId, Role, FullName FROM Users WHERE Login = @Login AND PasswordHash = @Hash";

            SqlParameter[] parameters = {
                new SqlParameter("@Login", login),
                new SqlParameter("@Hash", hash)
            };

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddRange(parameters);
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        CurrentUserId = reader.GetInt32(0);
                        CurrentUserRole = reader.GetString(1);
                        CurrentUserFullName = reader.GetString(2);
                        IsAuthenticated = true;
                        return true;
                    }
                }
            }
            return false;
        }

        public static void Logout()
        {
            CurrentUserId = 0;
            CurrentUserRole = null;
            CurrentUserFullName = null;
            IsAuthenticated = false;
        }

        public static DataTable GetAllUsers()
        {
            string query = "SELECT UserId, Login, Role, FullName FROM Users ORDER BY Role, FullName";
            return DatabaseHelper.ExecuteQuery(query);
        }
    }
}