namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    public class PasswordManager
    {
        private class KeyGenerator
        {
            public static string GetUniqueKey(int maxSize, string seed = null)
            {
                char[] chars = new char[62];

                chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();

                if (seed != null)
                {
                    chars = new char[seed.Length];

                    chars = seed.ToCharArray();
                }

                byte[] data = new byte[1];
                using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
                {
                    crypto.GetNonZeroBytes(data);
                    data = new byte[maxSize];
                    crypto.GetNonZeroBytes(data);
                }

                StringBuilder result = new StringBuilder(maxSize);
                foreach (byte b in data)
                {
                    result.Append(chars[b % chars.Length]);
                }

                return result.ToString();
            }
        }

        // The following constants may be changed without breaking existing hashes.
        public const int SALT_BYTE_SIZE = 24;
        public const int HASH_BYTE_SIZE = 24;
        public const int PBKDF2_ITERATIONS = 1000;

        public const int ITERATION_INDEX = 0;
        public const int SALT_INDEX = 1;
        public const int PBKDF2_INDEX = 2;

        /// <summary>
        /// Creates a salted PBKDF2 hash of the password.
        /// </summary>
        /// <param name="password">The password to hash.</param>
        /// <returns>The hash of the password.</returns>
        public static string CreateHash(string password, string hashAlgoName = "sha512")
        {
            // Generate a random salt
            RNGCryptoServiceProvider csprng = new RNGCryptoServiceProvider();
            byte[] salt = new byte[SALT_BYTE_SIZE];
            csprng.GetBytes(salt);

            // Hash the password and encode the parameters
            byte[] hash = PBKDF2(password, salt, PBKDF2_ITERATIONS, HASH_BYTE_SIZE, hashAlgoName);
            return hashAlgoName + ":" + PBKDF2_ITERATIONS + ":" +
                Convert.ToBase64String(salt) + ":" +
                Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Validates a password given a hash of the correct one.
        /// </summary>
        /// <param name="password">The password to check.</param>
        /// <param name="correctHash">A hash of the correct password.</param>
        /// <returns>True if the password is correct. False otherwise.</returns>
        public static bool ValidatePassword(string password, string correctHash)
        {
            string hashAlgoName = "sha1";

            if (correctHash.StartsWith("sha512:"))
            {
                correctHash = correctHash.Replace("sha512:", string.Empty);
                hashAlgoName = "sha512";
            }

            // Extract the parameters from the hash
            char[] delimiter = { ':' };
            string[] split = correctHash.Split(delimiter);

            if (split.Length == 4)
            {
                hashAlgoName = split[0];
                string[] copy = new string[3];
                Array.Copy(split, 1, copy, 0, 3);
                split = copy;
            }

            int iterations = int.Parse(split[ITERATION_INDEX]);
            byte[] salt = Convert.FromBase64String(split[SALT_INDEX]);
            byte[] hash = Convert.FromBase64String(split[PBKDF2_INDEX]);

            byte[] testHash = PBKDF2(password, salt, iterations, hash.Length, hashAlgoName);
            return SlowEquals(hash, testHash);
        }

        public static string GeneratePassword() =>
    KeyGenerator.GetUniqueKey(1, "ABCDEFGHIJKLMNOPQRSTUVWXYZ")
                               + KeyGenerator.GetUniqueKey(1, "0123456789")
                               + KeyGenerator.GetUniqueKey(1, ".-_")
                               + KeyGenerator.GetUniqueKey(8, "abcdefghijklmnopqrstuvwxyz0123456789");

        public static string GenerateHash() => CreateHash(GeneratePassword());

        /// <summary>
        /// Compares two byte arrays in length-constant time. This comparison
        /// method is used so that password hashes cannot be extracted from
        /// on-line systems using a timing attack and then attacked off-line.
        /// </summary>
        /// <param name="a">The first byte array.</param>
        /// <param name="b">The second byte array.</param>
        /// <returns>True if both byte arrays are equal. False otherwise.</returns>
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
            {
                diff |= (uint)(a[i] ^ b[i]);
            }

            return diff == 0;
        }

        /// <summary>
        /// Computes the PBKDF2-SHA1 hash of a password.
        /// </summary>
        /// <param name="password">The password to hash.</param>
        /// <param name="salt">The salt.</param>
        /// <param name="iterations">The PBKDF2 iteration count.</param>
        /// <param name="outputBytes">The length of the hash to generate, in bytes.</param>
        /// <returns>A hash of the password.</returns>
        private static byte[] PBKDF2(string password, byte[] salt, int iterations, int outputBytes, string hashAlgoName)
        {
            string algoNormalized = hashAlgoName.ToUpper(); // SHA1 / SHA512 etc.
            Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, new HashAlgorithmName(algoNormalized));
            return pbkdf2.GetBytes(outputBytes);
        }
    }
}
