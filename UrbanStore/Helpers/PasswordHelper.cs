using System.Security.Cryptography;
using System.Text;

namespace UrbanStore.Helpers
{
    public static class PasswordHelper
    {
        public static string Hash(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToHexString(hash).ToLowerInvariant();
            }
        }
    }
}
