using System.Security.Cryptography;
using System.Text;

namespace DatabaseProject.Data
{
    internal static class PasswordHasher
    {
        internal static string ComputeHash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password ?? string.Empty));
                StringBuilder builder = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }

        internal static bool Verify(string password, string expectedHash)
        {
            if (string.IsNullOrEmpty(expectedHash))
            {
                return false;
            }

            return ComputeHash(password) == expectedHash.Trim().ToLowerInvariant();
        }
    }
}
