using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.App_Start;
using WebApplication1.Models;

namespace WebApplication1.Areas.Admin.Controllers
{
    public class KhachhangController : Controller
    {
        // GET: Admin/Khachhang
        dbMarketEntities1 db=new dbMarketEntities1();

        [RoleConfig(tenchucnang = "Quanlykhachhang")]
        public ActionResult Index()
        {
            var list= db.Customers.ToList();
            return View(list);
        }
    }
}