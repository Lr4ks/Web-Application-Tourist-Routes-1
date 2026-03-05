using System.Security.Cryptography;
using System.Text;
namespace diplom.Server.Algorithms
{
    public class PasswordHash
    {
        private const int SaltSize = 16;

        // Размер хеша (рекомендуется 32+ байт)
        private const int HashSize = 32;

        // Количество итераций (рекомендуется 10000+)
        private const int Iterations = 10000;

        public static string HashPassword(string password)
        {
            // Генерация случайной соли
            byte[] salt;
            using (var rng = RandomNumberGenerator.Create())
            {
                salt = new byte[SaltSize];
                rng.GetBytes(salt);
            }

            // Создание хеша
            byte[] hash = PBKDF2(password, salt, Iterations, HashSize);

            // Формат: итерации:соль:хеш (все в base64)
            return $"{Iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }

        public static bool Verify(string password, string hashedPassword)
        {
            // Разбор сохраненного хеша
            var parts = hashedPassword.Split(':');
            if (parts.Length != 3) return false;

            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] originalHash = Convert.FromBase64String(parts[2]);

            // Вычисление нового хеша
            byte[] newHash = PBKDF2(password, salt, iterations, originalHash.Length);

            // Сравнение (защищенное от атак по времени)
            return SlowEquals(originalHash, newHash);
        }

        private static byte[] PBKDF2(string password, byte[] salt, int iterations, int outputBytes)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256);
            return pbkdf2.GetBytes(outputBytes);
        }

        // Сравнение с постоянным временем выполнения
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= (uint)(a[i] ^ b[i]);
            return diff == 0;
        }
    }
}
