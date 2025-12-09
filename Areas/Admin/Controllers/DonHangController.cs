    using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.App_Start;

namespace WebApplication1.Areas.Admin.Controllers
{
    public class DonHangController : Controller
    {
        // GET: Admin/DonHang

        mapDonHang map=new mapDonHang();
        dbMarketEntities1  db=new dbMarketEntities1();

        [RoleConfig(tenchucnang = "Quanlydonhang")]
        public ActionResult Index()
        {

            var list = map.Danhsach();
            ViewBag.tran = db.TransactStatus.ToList();

            return View(list);
        }

        public ActionResult XemDonHang(int? id)
        {
            var chitiet = map.Chitiet(id ?? 0);
            if (chitiet != null)
            {
                ViewBag.customer= db.Customers.Find(chitiet.CustomerID);
                ViewBag.ListOrder=db.OrderDetail.Where(item=> item.OrderID==chitiet.OrderID).ToList();
                

            }
            return View(chitiet);
        }

        public ActionResult SuaDonHang(int? id)
        {
            var chitiet = map.Chitiet(id ?? 0);
            if (chitiet != null)
            {
                ViewBag.customer = db.Customers.Find(chitiet.CustomerID);
                ViewBag.ListOrder = db.OrderDetail.Where(item => item.OrderID == chitiet.OrderID).ToList();
                ViewBag.ListSatus=db.TransactStatus.ToList();

            }
            return View(chitiet);
        }
        [HttpPost]
        public ActionResult SuaDonHang(int OrderID, int status)
        {
            var chitiet = db.Orders.Find(OrderID);
            if (chitiet != null)
            {
                chitiet.TransactStatusID = status;
                db.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Không tìm thấy đơn hàng." });
        }


        public ActionResult XemDonHangPDF(int? id)
        {
            var chitiet = map.Chitiet(id ?? 0);
            if (chitiet != null)
            {
                ViewBag.customer = db.Customers.Find(chitiet.CustomerID);
                ViewBag.ListOrder = db.OrderDetail.Where(item => item.OrderID == chitiet.OrderID).ToList();



                return new Rotativa.ViewAsPdf("XemDonHang_PDF", chitiet)
                {
                    FileName = $"DonHang_{id}.pdf",
                    PageSize = Rotativa.Options.Size.A4,
                    PageOrientation = Rotativa.Options.Orientation.Portrait,
                     PageMargins = new Rotativa.Options.Margins
                     {
                         Top = 5,
                         Bottom = 5,
                         Left = 5,
                         Right = 5
                     },
                    CustomSwitches = "--disable-smart-shrinking --print-media-type"
                };
            }

            return RedirectToAction("Index");
        }



    }
}