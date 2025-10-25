using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


namespace ProyectoCuotasPagos.Helpers
{
    public class PasswordHelper
    {
        public static string HashPassword(string password, string salt)
        {
            var combinedBytes = Encoding.UTF8.GetBytes(password + salt);
            using (var sha256 = SHA256.Create())
            {
                var hash = sha256.ComputeHash(combinedBytes);
                return Convert.ToBase64String(hash);
            }
        }
        public static bool VerifyPassword(string password, string hashGuardado, string salt)
        {
            var hashIngresado = HashPassword(password, salt);
            return hashIngresado == hashGuardado;

        }
    }
}
