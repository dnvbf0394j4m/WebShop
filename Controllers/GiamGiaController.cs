using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using static System.Collections.Specialized.BitVector32;

namespace WebApplication1.Controllers
{
    public class GiamGiaController : Controller
    {
        // GET: GiamGia
        dbMarketEntities1 db = new dbMarketEntities1();

        public ActionResult Index()
        {
            var sp = db.Prodcuts
                      .Where(item => item.Bestseller == true
                                  && item.Active == true
                                  && item.Homeflag == true
                                  && item.Discount>0
                                  && item.uniStock>0)
                      .ToList();

            var listIMG = db.ImgProducts.Where(item => item.IsPrimary == true).ToList();
            ViewData["img"] = listIMG;
            var promtion = db.Promotion.Find(1);

            ViewBag.promotion= promtion;
            return View(sp);
        }


        public ActionResult Sort(int option)
        {
            // Lấy danh sách sản phẩm từ DB hoặc nguồn dữ liệu
            var products = db.Prodcuts
                       .Where(item => item.Bestseller == true
                                   && item.Active == true
                                   && item.Homeflag == true
                                   && item.Discount > 0
                                   && item.uniStock > 0)
                       .ToList();


            switch (option)
            {
                case 1: // Giá giảm dần
                    products = products.OrderByDescending(p => p.Price).ToList();
                    break;
                case 2: // Giá tăng dần
                    products = products.OrderBy(p => p.Price).ToList();
                    break;
                default: // Mới nhất (theo ngày tạo hoặc id)
                    products = products.OrderByDescending(p => p.DateCreate).ToList();
                    break;
            }

            var listIMG = db.ImgProducts.Where(item => item.IsPrimary == true).ToList();
            ViewData["img"] = listIMG;

            return PartialView("_ProductListPartial", products.ToList());
        }






    }
}
