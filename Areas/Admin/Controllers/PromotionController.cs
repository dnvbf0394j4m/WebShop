using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Areas.Admin.Controllers
{
    public class PromotionController : Controller
    {
        // GET: Admin/Promotion
        dbMarketEntities1 db = new dbMarketEntities1();
        public ActionResult Index()
        {
            var item = db.Promotion.Find(1);
            return View(item);
        }


        [HttpPost]
        public JsonResult suaPromotion(int? id, string data)
        {
            var item = db.Promotion.Find(id);
            if (item != null)
            {
                item.datePromotion = DateTime.Parse(data);
                db.SaveChanges();
                return Json(new { success = true });

            }
            return Json(new { success = false });
        }
    }
}