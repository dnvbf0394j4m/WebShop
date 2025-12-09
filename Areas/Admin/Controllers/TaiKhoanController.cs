using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using System.Security.Cryptography;
using System.Text;
using WebApplication1.App_Start;
namespace WebApplication1.Areas.Admin.Controllers
{
    public class TaiKhoanController : Controller
    {
        dbMarketEntities1 db=new dbMarketEntities1();
        // GET: Admin/TaiKhoan
        mapTaiKhoan tk=new mapTaiKhoan();


        [RoleConfig(tenchucnang ="xem phan quyen")]
        public ActionResult Danhsach()
        {


            return View(tk.Danhsach());
        }

        public ActionResult Themmoi() { 
            return View();
        }
        [HttpPost]
        
        public ActionResult Themmoi(Account model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("Phone", "Vui lòng nhập số điện thoại");
                return View(model);

            }
            
                if (tk.themmoi(model)) { 
                    return RedirectToAction("Danhsach");
                }

            return View(model);

           
        }

        public ActionResult Sua(int? id)
        {
            var tim=db.Account.Find(id);
            if (tim != null) {
                ViewBag.Role = db.Roles.ToList();
                return View(tim);
            }
            
            return RedirectToAction("DanhSach");
        }

        [HttpPost]
        public ActionResult Sua(Account model) {
            if (ModelState.IsValid) {
                ViewBag.Role = db.Roles.ToList();
                return View(model);
            }

            var tim = db.Account.Find(model.AccountID);
            if (tim != null)
            {
                tim.Phone = model.Phone;
                tim.Email = model.Email;
                tim.Active = model.Active;
                tim.Fullname = model.Fullname;
                tim.RoleID = model.RoleID;
                db.SaveChanges();
                return RedirectToAction("DanhSach");
            }
            return RedirectToAction("DanhSach");


        }

        [HttpPost]

        public JsonResult xoataikhoan(int id)
        {
            try
            {
                var tim = db.Account.Find(id);
                if (tim != null)
                {
                    db.Account.Remove(tim);
                    db.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
            }
            catch (Exception ex)
            {
                // Trả về lỗi để kiểm tra từ phía client
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
