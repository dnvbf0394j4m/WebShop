using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.App_Start;
namespace WebApplication1.Areas.Admin.Controllers
{
    public class SanPhamController : Controller
    {
        mapProDucts map=new mapProDucts();
        dbMarketEntities1 db=new dbMarketEntities1();
        // GET: Admin/SanPham
        [RoleConfig(tenchucnang = "Quanlysanpham")]
        public ActionResult DanhSach()
        {
            var categories = db.Categories.ToList();
            ViewData["Cat"] = categories;

            var listIMG= db.ImgProducts.ToList();
            ViewData["img"] = listIMG;
            var list = map.Danhsach();
            return View(list);
        }

        public ActionResult ThemSanPham()
        {
            var categories = db.Categories.ToList();
            ViewData["Cat"] = categories;
            ViewBag.listIgme = null;
            return View(new Prodcuts());
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemSanPham(Prodcuts pro,List<string> Images, List<int> check)
        {

            

            if (!ModelState.IsValid)
            {
                var categories = db.Categories.ToList();
                ViewData["Cat"] = categories;
                
                if (Images == null)
                {
                    ModelState.AddModelError("Thumb", "vui lòng chọn ảnh");
                   
                }
                else
                {
                    ViewBag.listImge = Images.ToList();
                }
                return View(pro);
            }
           


            if (Images != null && Images.Count > 0)
            {
                for (int i = 0; i < Images.Count; i++)
                {
                    if (i + 1 == check[0] || i + 1 == check[1])
                    {
                        pro.ImgProducts.Add(new ImgProducts
                        {
                            ProductID = pro.ProductID,
                            UrlImg = Images[i],
                            IsPrimary = true,
                        });
                    }
                    else
                    {
                        pro.ImgProducts.Add(new ImgProducts
                        {
                            ProductID = pro.ProductID,
                            UrlImg = Images[i],
                            IsPrimary = false,
                        });
                    }
                }

            }
                pro.DateCreate = DateTime.Now;
               
                db.Prodcuts.Add(pro);
                db.SaveChanges();

                return RedirectToAction("DanhSach");
            
            
            
        }

        [HttpPost]
       
        public JsonResult XoaSanPham(int id)
        {
            try
            {
                var tim = db.Prodcuts.Find(id);
                if (tim != null)
                {
                    db.Prodcuts.Remove(tim); 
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

        
        public ActionResult SuaSanPham(int? id)
        {
            var tim =map.chitiet(id??0);
            if(tim != null)
            {
                var categories = db.Categories.ToList();
                ViewData["Cat"] = categories;
                return View(tim);
            }
            return RedirectToAction("DanhSach");
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SuaSanPham(Prodcuts pr)
        {
            if (!ModelState.IsValid) {
                var categories = db.Categories.ToList();
                ViewData["Cat"] = categories;
                return View(pr);
            }
            map.chinhsua(pr);
            
                return RedirectToAction("DanhSach");
            



        }


        public ActionResult Chitiet(int? id)
        {
            var tim =db.Prodcuts.Find(id??0);
            if (tim != null)
            {
                return View(tim);
            }
            return RedirectToAction("DanhSach");
        }

        [HttpPost]
        public JsonResult check(int id, string type)
        {
            var sp = db.Prodcuts.Find(id);
            if (sp == null)
            {
                return Json(new { success = false });
            }

            bool newValue = false;

            switch (type)
            {
                case "Homeflag":
                    sp.Homeflag = !sp.Homeflag;
                    newValue = sp.Homeflag;
                    break;
                case "Bestseller":
                    sp.Bestseller = !sp.Bestseller;
                    newValue = sp.Bestseller;
                    break;
                case "Active":
                    sp.Active = !sp.Active;
                    newValue = sp.Active;
                    break;
                default:
                    return Json(new { success = false });
            }

            db.SaveChanges();
            return Json(new { success = true, newValue = newValue });
        }
    }
}