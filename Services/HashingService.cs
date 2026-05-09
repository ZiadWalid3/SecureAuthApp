using System.Security.Cryptography;
using System.Text;

namespace SecureAuthApp.Services
{
    /// <summary>
    /// Hashes passwords using MD5 as required by the project spec.
    /// Note: MD5 is NOT recommended for production — use BCrypt/Argon2 in real apps.
    /// </summary>
    public class HashingService
    {
        /// <summary>Returns the MD5 hex hash of the given plain-text password.</summary>
        public string HashPassword(string password)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(password);
            byte[] hashBytes = MD5.HashData(inputBytes);
            return Convert.ToHexString(hashBytes).ToLower(); // e.g. "5f4dcc3b..."
        }

        /// <summary>Compares a plain-text password to a stored MD5 hash.</summary>
        public bool VerifyPassword(string password, string storedHash)
        {
            string hash = HashPassword(password);
            return hash == storedHash;
        }
    }
}
