using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CategoriController : Controller
    {
        // GET: Categori
        dbMarketEntities1 db= new dbMarketEntities1();
        public ActionResult DomeBe(int? page)
        {
            var sp = db.Prodcuts
                      .Where(item => item.Active == true
                                  && item.Homeflag == true && item.CatID == 1).OrderByDescending(item => item.DateCreate);
                      
            var listIMG = db.ImgProducts.Where(item => item.IsPrimary == true).ToList();
            ViewData["img"] = listIMG;
            ViewBag.title = "Do Me&Be";
            int pageSize = 2; // Số lượng tin tức trên mỗi trang
            int pageNumber = (page ?? 1); // Trang hiện tại, mặc định là 1

            
            return View(sp.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult DoCongNghe(int? page)
        {
            var sp = db.Prodcuts
                      .Where(item => item.Active == true
                                  && item.Homeflag == true && item.CatID == 2).OrderByDescending(item => item.DateCreate);

            var listIMG = db.ImgProducts.Where(item => item.IsPrimary == true).ToList();
            ViewData["img"] = listIMG;
            ViewBag.title = "Do Cong Nghe";
            int pageSize = 2; 
            int pageNumber = (page ?? 1); 


            return View(sp.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult DoDetMay(int? page)
        {
            var sp = db.Prodcuts
                      .Where(item => item.Active == true
                                  && item.Homeflag == true && item.CatID == 3).OrderByDescending(item => item.DateCreate);

            var listIMG = db.ImgProducts.Where(item => item.IsPrimary == true).ToList();
            ViewData["img"] = listIMG;
            ViewBag.title = "Do Det May";
            int pageSize = 2; 
            int pageNumber = (page ?? 1); 


            return View(sp.ToPagedList(pageNumber, pageSize));
        }
    }
}