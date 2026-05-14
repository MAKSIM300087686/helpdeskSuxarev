using System;
using System.Security.Cryptography;
using System.Text;

namespace HelpDesk.Security
{
    /// <summary>
    /// Хэширование паролей: SHA-256 от строки (соль + пароль).
    /// Соль — 16 случайных байт в hex (32 символа).
    /// </summary>
    public static class PasswordHasher
    {
        /// <summary>Генерирует случайную соль 16 байт = 32 hex-символа.</summary>
        public static string GenerateSalt()
        {
            byte[] bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return BytesToHex(bytes);
        }

        /// <summary>Вычисляет SHA-256 от (соль + пароль).</summary>
        public static string ComputeHash(string salt, string password)
        {
            byte[] data = Encoding.UTF8.GetBytes(salt + password);
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(data);
                return BytesToHex(hash);
            }
        }

        /// <summary>Проверяет пароль по сохранённым соли и хэшу.</summary>
        public static bool Verify(string password, string salt, string expectedHash)
        {
            string actual = ComputeHash(salt, password);
            return string.Equals(actual, expectedHash, StringComparison.OrdinalIgnoreCase);
        }

        private static string BytesToHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}
