using System;
using System.Security.Cryptography;

namespace Week3_Prototype
{
    public static class PasswordHelper
    {
        private const int Iterations = 600000;

        public static void Create(string password, out byte[] salt, out byte[] hash)
        {
            salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            hash = Derive(password, salt);
        }

        public static bool Check(string password, byte[] salt, byte[] savedHash)
        {
            byte[] hash = Derive(password, salt);
            if (hash.Length != savedHash.Length) return false;

            int diff = 0;
            for (int i = 0; i < hash.Length; i++)
            {
                diff |= hash[i] ^ savedHash[i];
            }
            return diff == 0;
        }

        private static byte[] Derive(string password, byte[] salt)
        {
            using (var kdf = new Rfc2898DeriveBytes(
                password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return kdf.GetBytes(32);
            }
        }
    }
}