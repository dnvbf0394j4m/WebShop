    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using WebApplication1.Models;

    namespace WebApplication1.Areas.Admin.Controllers
    {
        public class ImgSanPhamController : Controller
        {
            // GET: Admin/ImgSanPham
            dbMarketEntities1 db= new dbMarketEntities1();
            public ActionResult Index(int id)

            {
                var tim = db.ImgProducts.Where(item=> item.ProductID == id).ToList();
                ViewBag.Id = id;
                return View(tim);
            }

            [HttpPost]
            public JsonResult ThemAnh(int? id, string url)
            {
                if(id != null )
                {
                    db.ImgProducts.Add(new ImgProducts { ProductID = id,UrlImg=url });
                    db.SaveChanges();
                    return Json(new {succes=true});
                }
                return Json(new {succes=false});
            }

            [HttpPost]
            public JsonResult Xoa1Anh(int? id)
            {
                var tim = db.ImgProducts.Find(id);
                if (tim != null)
                {
                    db.ImgProducts.Remove(tim);
                    db.SaveChanges();
                    return Json(new { succes = true });
                }
                return Json(new { succes = false });

            }
        }
    }