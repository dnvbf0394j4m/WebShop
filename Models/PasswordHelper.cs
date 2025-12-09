using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace WebApplication1.Models
{
    public class PasswordHelper
    {
        public static string GenerateSalt()
        {
            var rng = new RNGCryptoServiceProvider();
            byte[] saltBytes = new byte[16];
            rng.GetBytes(saltBytes);
            return Convert.ToBase64String(saltBytes);
        }

        public static string HashPassword(string password, string salt)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] saltBytes = Convert.FromBase64String(salt); // vì salt được lưu dưới dạng Base64

                // Nối mảng byte đúng cách
                byte[] combinedBytes = passwordBytes.Concat(saltBytes).ToArray();

                byte[] hash = sha.ComputeHash(combinedBytes);
                return Convert.ToBase64String(hash);
            }
        }


    }

}