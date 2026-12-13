using System;
using System.Security.Cryptography;

namespace resaletryst.Admin
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 600000, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(32);
            }

            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string storedHash)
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

                byte[] newHash;
                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 600000, HashAlgorithmName.SHA256))
                {
                    newHash = pbkdf2.GetBytes(32);
                }

                int diff = 0;
                for (int i = 0; i < 32; i++)
                {
                    diff |= oldHash[i] ^ newHash[i];
                }
                return diff == 0;
            }
            catch
            {
                return false;
            }
        }
    }
}