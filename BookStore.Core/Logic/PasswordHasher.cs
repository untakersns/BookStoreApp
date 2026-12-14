using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace BookStore.Core.Logic
{
    public static class PasswordHasher
    {
        public static string GenerateSalt()
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);

            return Convert.ToBase64String(saltBytes);
        }

        public static string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] combinedBytes =
                    Encoding.UTF8.GetBytes(password + salt);

                byte[] hashBytes = sha256.ComputeHash(combinedBytes);

                return Convert.ToBase64String(hashBytes);
            }
        }

        public static bool VerifyPassword(
            string enteredPassword,
            string storedHash,
            string storedSalt)
        {
            string computedHash = HashPassword(
                enteredPassword,
                storedSalt);

            return computedHash == storedHash;
        }
    }
}
