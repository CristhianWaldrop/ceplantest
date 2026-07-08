using System.Security.Cryptography;

namespace CeplanTest.Data
{
    /// <summary>
    /// Utilidad para hashear y verificar contraseñas usando PBKDF2 (SHA256).
    /// No requiere paquetes NuGet externos: usa System.Security.Cryptography, incluido en .NET.
    /// Formato de almacenamiento: "{iteraciones}.{saltBase64}.{hashBase64}"
    /// </summary>
    public static class PasswordHelper
    {
        private const int Iterations = 100000;
        private const int SaltSize = 16; // bytes
        private const int KeySize = 32;  // bytes

        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split('.', 3);
            if (parts.Length != 3) return false;

            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expectedHash = Convert.FromBase64String(parts[2]);

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
    }
}
