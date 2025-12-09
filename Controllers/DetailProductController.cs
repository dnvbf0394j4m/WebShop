using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class DetailProductController : Controller
    {
        dbMarketEntities1 db =new dbMarketEntities1();
        // GET: DetailProduct
        public ActionResult Index(int? id)
        {
            var tim= db.Prodcuts.Find(id??0);
            var list= db.ImgProducts.Where(item=> item.ProductID == id).ToList();
            ViewData["img"] = list;
            return View(tim);
        }
    }
}