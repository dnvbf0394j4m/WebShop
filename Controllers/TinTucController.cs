using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using PagedList;
using System.Web.UI;
using Antlr.Runtime.Tree;

namespace WebApplication1.Controllers
{
    public class TinTucController : Controller
    {
        // GET: TinTuc
        dbMarketEntities1 db= new dbMarketEntities1();
        mapTinTuc map=new mapTinTuc();
        public ActionResult Index(int? page)
        {
            int pageSize = 2; 
            int pageNumber = (page ?? 1); 

            List<TinTuc> tinTucList = map.Danhsach(); 

            return View(tinTucList.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Chitiet(int? id)
        {
            var tim=map.chitiet(id??0);
            return View(tim);
        }

        

         public PartialViewResult BaiViet()
        {
            var sp = db.TinTuc
                       .OrderByDescending(item => item.NgayDang).Skip(0).Take(8)
                       .ToList();
            //var listIMG = db.ImgProducts.Where(item => item.IsPrimary == true).ToList();
            //ViewData["img"] = listIMG;
            ViewBag.title = "Bai Viet Lien Quan";
            return PartialView(@"~/Views/Shared/_Products.cshtml", sp);
        }

    }
}