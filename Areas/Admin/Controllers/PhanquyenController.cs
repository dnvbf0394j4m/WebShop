using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Areas.Admin.Controllers
{
    public class PhanquyenController : Controller
    {
        // GET: Admin/Phanquyen
        mapPhanquyen pq = new mapPhanquyen();
        public ActionResult DanhSach()
        {
            var list = pq.Danhsach();
            return View(list);
        }

        public ActionResult Chinhsua(int? id)
        {
            var tim = pq.Timkiem(id??0);
            if (tim != null)
            {
                return View(tim);
            }
            return RedirectToAction("Danhsach");
        }

        [HttpPost]
        public ActionResult Chinhsua(Roles roles) { 
            
            if(pq.Sua(roles)== true)
            {
                return RedirectToAction("Danhsach");
            }
            return View(roles);
        }

        public ActionResult Xoa(int? id) { 
             
            if(pq.xoa(id??0)== true)
            {
                return RedirectToAction("Danhsach");
            }
            return View(id);
        }
    }
}