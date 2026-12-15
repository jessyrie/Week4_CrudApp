using System;
using System.Security.Cryptography;
using System.Text;

namespace Week4_CrudApp
{
    static class SecurityHelper
    {
        // Hash password with salt — NEVER store plain text passwords!
        public static string HashPassword(string password, out string salt)
        {
            salt = GenerateSalt();
            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                Encoding.UTF8.GetBytes(salt),
                iterations: 100000,
                hashAlgorithm: HashAlgorithmName.SHA256);

            byte[] hash = pbkdf2.GetBytes(32);
            return Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string storedHash, string salt)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                Encoding.UTF8.GetBytes(salt),
                iterations: 100000,
                hashAlgorithm: HashAlgorithmName.SHA256);

            byte[] computedHash = pbkdf2.GetBytes(32);
            byte[] storedHashBytes = Convert.FromBase64String(storedHash);

            return BitConverter.ToString(computedHash) == BitConverter.ToString(storedHashBytes);
        }

        private static string GenerateSalt()
        {
            byte[] bytes = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
