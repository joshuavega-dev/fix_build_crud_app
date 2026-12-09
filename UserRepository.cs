using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class UserRepository
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4Db;Integrated Security=true;TrustServerCertificate=true;";

        public bool Create(string username, string password)
        {
            PasswordHelper.Create(password, out byte[] salt, out byte[] hash);

            const string sql =
                "INSERT INTO Users (Username, Salt, Hash) VALUES (@u, @s, @h)";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = username.Trim();
                cmd.Parameters.Add("@s", SqlDbType.VarBinary, 16).Value = salt;
                cmd.Parameters.Add("@h", SqlDbType.VarBinary, 32).Value = hash;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool Verify(string username, string password)
        {
            const string sql = "SELECT Salt, Hash FROM Users WHERE Username = @u";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = username.Trim();
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return false;

                    byte[] salt = (byte[])reader["Salt"];
                    byte[] hash = (byte[])reader["Hash"];
                    return PasswordHelper.Check(password, salt, hash);
                }
            }
        }
    }
}