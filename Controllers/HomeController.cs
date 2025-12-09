using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    
    public class HomeController : Controller
    {

        dbMarketEntities1 db =new dbMarketEntities1();
        public ActionResult Index()
        {
            
            return View();
        }

        public PartialViewResult SPHot()
        {
            if (db == null) throw new Exception("Database context is null");

            var sp = db.Prodcuts
                       .Where(item => item.Bestseller == true
                                   && item.Active == true
                                   && item.Homeflag == true)
                       .ToList();
            var listIMG = db.ImgProducts.Where(item=> item.IsPrimary==true).ToList();
            ViewData["img"] = listIMG;
            ViewBag.title = "San Pham Hot";

            return PartialView("~/Views/Shared/_Products.cshtml", sp);
        }

        public PartialViewResult SpMoi() {
            var sp = db.Prodcuts
                       .Where(item =>  item.Active == true
                                   && item.Homeflag == true).OrderByDescending(item=>item.DateCreate).Skip(0).Take(8)
                       .ToList();
            var listIMG = db.ImgProducts.Where(item => item.IsPrimary == true).ToList();
            ViewData["img"] = listIMG;
            ViewBag.title = "San Pham Moi";
            return PartialView(@"~/Views/Shared/_Products.cshtml",sp);
        }

        public PartialViewResult DeMeBe()
        {
            var sp = db.Prodcuts
                       .Where(item => item.Active == true
                                   && item.Homeflag == true && item.CatID==1).OrderByDescending(item => item.DateCreate).Skip(0).Take(8)
                       .ToList();
            var listIMG = db.ImgProducts.Where(item => item.IsPrimary == true).ToList();
            ViewData["img"] = listIMG;
            ViewBag.title = "Do Me&Be";
            return PartialView(@"~/Views/Shared/_Products.cshtml", sp);
        }
        public PartialViewResult DoCongNghe()
        {
            var sp = db.Prodcuts
                       .Where(item => item.Active == true
                                   && item.Homeflag == true && item.CatID == 2).OrderByDescending(item => item.DateCreate).Skip(0).Take(8)
                       .ToList();
            var listIMG = db.ImgProducts.Where(item => item.IsPrimary == true).ToList();
            ViewData["img"] = listIMG;
            ViewBag.title = "Do Cong nghe";
            return PartialView(@"~/Views/Shared/_Products.cshtml", sp);
        }
        public PartialViewResult DoDetMay()
        {
            var sp = db.Prodcuts
                       .Where(item => item.Active == true
                                   && item.Homeflag == true && item.CatID == 3).OrderByDescending(item => item.DateCreate).Skip(0).Take(8)
                       .ToList();
            var listIMG = db.ImgProducts.Where(item => item.IsPrimary == true).ToList();
            ViewData["img"] = listIMG;
            ViewBag.title = "Do Det May";
            return PartialView(@"~/Views/Shared/_Products.cshtml", sp);
        }

    }
}