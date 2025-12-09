using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI.WebControls;
using WebApplication1.Models;
using System.Security.Cryptography;
using System.Text;
namespace WebApplication1.Models
{
    public class mapTaiKhoan
    {
        dbMarketEntities1 db=new dbMarketEntities1();

        public List<Account> Danhsach()
        {
            try
            {
                return db.Account.ToList();
            }
            catch (Exception ex) {
                return new List<Account>();
            }
        }

        public Account chitiet(int id)
        {
            try
            {
                var tk = db.Account.Find(id);
                return tk;
            }
            catch (Exception ex)
            {
                return new Account();
            }

        }


        public bool themmoi(Account ok)
        {
            try
            {
                if (string.IsNullOrEmpty(ok.Password))
                    throw new Exception("Mật khẩu không được để trống!");

                string salt = GenerateSalt();
                if (string.IsNullOrEmpty(salt))
                    throw new Exception("Lỗi khi tạo salt!");

                string hashedPassword = HashPassword(ok.Password, salt);
                if (string.IsNullOrEmpty(hashedPassword))
                    throw new Exception("Lỗi khi hash mật khẩu!");

                ok.Password = hashedPassword;
                ok.Salt = salt;
                ok.CreateDate = DateTime.Now;
                ok.LastLogin = null;

                db.Account.Add(ok);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Lỗi: {ex.Message}");
                return false;
            }
        }
         public  string GenerateSalt(int size = 16)
        {
            byte[] saltBytes = new byte[size];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        public  string HashPassword(string password, string salt)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password + salt);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }

   

}