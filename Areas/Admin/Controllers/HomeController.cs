using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.App_Start;
namespace WebApplication1.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        // GET: Admin/Home
        dbMarketEntities1 db=new dbMarketEntities1();
        [RoleConfig(tenchucnang ="Index")]
        public ActionResult Index()
        {

            ViewBag.TotalOrders = db.Orders.Count();
            var todayRevenue = db.Orders
                     .Where(x => DbFunctions.TruncateTime(x.OrderDate) == DbFunctions.TruncateTime(DateTime.Now))
                     .Sum(x => x.TotalPrice);

            var today = DateTime.Today;
            var orders = db.Orders.ToList();
            //var revenueByDay = new float[7];
            //for (int i = 0; i <7; i++)
            //{
            //    var day = today.AddDays(i+1);
            //    revenueByDay[i+1] = orders
            //        .Where(x => DbFunctions.TruncateTime(x.OrderDate) == day)
            //        .Sum(x => x.TotalPrice);
            //}
            //ViewBag.Revenue7Days = revenueByDay.ToList();

            ViewBag.TodayRevenue = todayRevenue ?? 0;

            
            ViewBag.CustomerCount = db.Customers.Count();


            ViewBag.CountGiao = orders.Count(x => x.TransactStatusID == 5); 
            ViewBag.CountXuLy = orders.Count(x => x.TransactStatusID == 1); 
            ViewBag.CountHuy = orders.Count(x => x.TransactStatusID == 4);  
            return View();
        }
        
        public ActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = db.Account.FirstOrDefault(u => u.Email == model.Email);

                if (user != null)
                {
                    string inputPassword = model.Password.Trim();
                    if (string.IsNullOrEmpty(user.Salt))
                    {
                        ModelState.AddModelError("", "Tài khoản khong hop le.");
                        return View(model);
                    }

                    // Lấy salt và hash lại password
                    string hashedInput = PasswordHelper.HashPassword(inputPassword, user.Salt);

                    if (hashedInput == user.Password)
                    {
                        SesionConfig.SetUser(user);

                        return RedirectToAction("Index", "Home", new {area="Admin"});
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

        public ActionResult Register() { 
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {

                // Kiểm tra email đã tồn tại chưa
                var existingUser = db.Account.FirstOrDefault(u => u.Email == model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại");
                    return View(model);
                }

                

                // Tạo salt
                string salt = PasswordHelper.GenerateSalt();

                // Hash mật khẩu với salt
                string hashedPassword = PasswordHelper.HashPassword(model.Password.Trim(), salt);

                // Tạo user để lưu
                var account = new Account
                {
                    Fullname = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    Password = hashedPassword,
                    Salt = salt,
                    CreateDate = DateTime.Now,
                    Active = true,
                    RoleID=2,
                };

                db.Account.Add(account);
                db.SaveChanges();

                return RedirectToAction("Login", "Home", new {area="Admin"});
            }

            return View(model);
        }



        [HttpGet]
        public JsonResult DangXuat()
        {
            if (SesionConfig.GetUser() != null)
            {
                SesionConfig.SetUser(null);
                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { success = false });

        }
        [RoleConfig]
        public ActionResult Loiquanquyen() { 
            return View();
        }
    }
}