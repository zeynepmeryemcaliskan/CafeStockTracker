using CafeStockTracker.Models;

namespace CafeStockTracker.Data
{
    /// <summary>Data access for the Staff table. Every query is parameterized.</summary>
    public static class StaffRepo
    {
        public static int Add(string username, string fullName, string role, string password)
        {
            string salt = Password.NewSalt();
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO Staff (Username, FullName, Role, PasswordHash, Salt) " +
                    "VALUES (@k, @a, @r, @h, @s); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@k", username);
                cmd.Parameters.AddWithValue("@a", fullName);
                cmd.Parameters.AddWithValue("@r", role);
                cmd.Parameters.AddWithValue("@h", Password.Hash(password, salt));
                cmd.Parameters.AddWithValue("@s", salt);
                return System.Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>
        /// Returns the user when the name and password match, otherwise null.
        /// The password is compared as a salted hash, never as plain text.
        /// </summary>
        public static Staff Verify(string username, string password)
        {
            using (var conn = Db.Open())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT Id, Username, FullName, Role, PasswordHash, Salt FROM Staff WHERE Username = @k";
                cmd.Parameters.AddWithValue("@k", username);
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    if (!Password.Verify(password, r.GetString(5), r.GetString(4))) return null;
                    return Staff.Create(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3));
                }
            }
        }
    }
}
