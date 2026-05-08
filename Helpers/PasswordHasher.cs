using System;
using System.Security.Cryptography;
using System.Text;
using System.Linq;

namespace Multipage_elerning_platform_backend.Helpers
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            using (var hmac = new HMACSHA512())
            {
                var salt = hmac.Key;
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPassword(string hashedPassword, string passwordToVerify)
        {
            var parts = hashedPassword.Split(':');
            var salt = Convert.FromBase64String(parts[0]);
            var hash = Convert.FromBase64String(parts[1]);

            using (var hmac = new HMACSHA512(salt))
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(passwordToVerify));
                return computedHash.SequenceEqual(hash);
            }
        }
    }
}