using System;
using System.Security.Cryptography;
using System.Text;

namespace CafeStockTracker.Data
{
    /// <summary>
    /// Habit 2 (Week 13): password hashing — SHA-256 plus salt.
    /// The database never stores the password itself, only salt + hash.
    /// A random salt per user means two users with the same password
    /// still get different hashes.
    /// </summary>
    public static class Password
    {
        public static string NewSalt()
        {
            byte[] bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }

        public static string Hash(string password, string salt)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(salt + password));
                return Convert.ToBase64String(hash);
            }
        }

        public static bool Verify(string password, string salt, string expectedHash)
            => Hash(password, salt) == expectedHash;
    }
}
