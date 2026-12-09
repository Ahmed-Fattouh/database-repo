
using System;
using System.Security.Cryptography;

namespace ResaleTrust.Buyer
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32
            );

            return Convert.ToBase64String(salt)
                + ":"
                + Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(
            string password, string storedHash)
        {
            try
            {
                string[] parts = storedHash.Split(':');

                if (parts.Length != 2)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] oldHash = Convert.FromBase64String(parts[1]);

                if (salt.Length != 16 || oldHash.Length != 32)
                    return false;

                byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    600000,
                    HashAlgorithmName.SHA256,
                    32
                );

                return CryptographicOperations.FixedTimeEquals(
                    oldHash, newHash
                );
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
