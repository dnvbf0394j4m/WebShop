using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;


namespace WebApplication1.Controllers
{

    public class UserController : Controller
    {
        // GET: User
        dbMarketEntities1 db = new dbMarketEntities1();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DangNhap()
        {


            return View(new LoginViewModel());

        }

        [HttpPost]
        public ActionResult DangNhap(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = db.Customers.FirstOrDefault(u => u.Email == model.Email);

                if (user != null)
                {
                    string inputPassword = model.Password.Trim();
                    
                    string hashedInput = PasswordHelper.HashPassword(inputPassword, user.Salt);

                    if (hashedInput == user.Password)
                    {
                        
                        HttpCookie userCookie = new HttpCookie("UserLogin");
                        userCookie["UserID"] = user.CustomerID.ToString();
                        userCookie["FullName"] = user.FullName;

                        
                        userCookie.Expires = DateTime.Now.AddDays(1);

                        
                        Response.Cookies.Add(userCookie);

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Mật khẩu không đúng");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Email không tồn tại");
                }
            }

            return View(model);
        }


        public ActionResult DangKy()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public ActionResult DangKy(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {

               
                var existingUser = db.Customers.FirstOrDefault(u => u.Email == model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại");
                    return View(model);
                }

               
                string salt = PasswordHelper.GenerateSalt();

               
                string hashedPassword = PasswordHelper.HashPassword(model.Password.Trim(), salt);

               
                var customer = new Customers
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    Password = hashedPassword,
                    Salt = salt,
                    CreateDate = DateTime.Now,
                    Active = true
                };

                db.Customers.Add(customer);
                db.SaveChanges();

                return RedirectToAction("DangNhap");
            }

            return View(model);
        }


        [HttpGet]
        public JsonResult DangXuat()
        {
            if (Request.Cookies["UserLogin"] != null)
            {
                HttpCookie user = new HttpCookie("UserLogin");
                user.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(user);
                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { success = false });

        }
    }
}