using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CustomerInforController : Controller
    {
        dbMarketEntities1 db = new dbMarketEntities1();
        // GET: CustomerInfor
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Edit()
        {
            HttpCookie user = Request.Cookies["UserLogin"];
            if (user != null)
            {
                var ok = Convert.ToInt32(user["UserID"]);
                var timkiem = db.Customers.Find(ok);
                ViewBag.Location = db.Locations.Where(item => item.Levels == 1).ToList();
                ViewBag.findistrict = db.Locations.Where(item => item.Levels == 2 && item.ParentCode == timkiem.LocationID).ToList();
                ViewBag.findWard = db.Locations.Where(item => item.Levels == 3 && item.ParentCode == timkiem.District).ToList();
                return View(timkiem);
            }
            return RedirectToAction("Index", "Home");


        }

        [HttpPost]
        public ActionResult Edit(Customers cus)
        {
            if (cus != null)
            {
                var timCustomer = db.Customers.Find(cus.CustomerID);
                timCustomer.FullName = cus.FullName;
                timCustomer.Address = cus.Address;
                timCustomer.birday = cus.birday;
                timCustomer.Email = cus.Email;
                timCustomer.Phone = cus.Phone;
                timCustomer.LocationID = cus.LocationID;
                timCustomer.Ward = cus.Ward;
                timCustomer.District = cus.District;
                db.SaveChanges();
                return RedirectToAction("Index");

            }
            return View(cus);
        }

        [HttpPost]
        public JsonResult ditrict(string name)
        {
            var TimTinh = db.Locations.FirstOrDefault(l => l.Name == name && l.Levels == 1);
            if (TimTinh != null)
            {
                var districts = db.Locations
                              .Where(l => l.Levels == 2 && l.ParentCode == TimTinh.LocationID)
                              .ToList();
                if (districts != null && districts.Count > 0)
                {
                    return Json(new { success = true, district = districts });
                }
                return Json(new { success = false });
            }
            return Json(new { success = false });




        }

        [HttpPost]
        public JsonResult ward(string name)
        {
            var TimTinh = db.Locations.FirstOrDefault(l => l.Name == name && l.Levels == 2);
            if (TimTinh != null)
            {
                var districts = db.Locations
                              .Where(l => l.Levels == 3 && l.ParentCode == TimTinh.LocationID)
                              .ToList();
                if (districts != null && districts.Count > 0)
                {
                    return Json(new { success = true, district = districts });
                }
                return Json(new { success = false });
            }
            return Json(new { success = false });




        }

        public ActionResult Order()
        {
            HttpCookie user = Request.Cookies["UserLogin"];
            if (user != null && !string.IsNullOrEmpty(user["UserID"]))
            {
                if (int.TryParse(user["UserID"], out int customerId))
                {
                    var orders = db.Orders
                        .Where(o => o.CustomerID == customerId)
                        .ToList();

                    var result = new List<OrderWithDetailsViewModel>();

                    foreach (var order in orders)
                    {
                        var orderDetails = db.OrderDetail
                            .Where(od => od.OrderID == order.OrderID)
                            .ToList();

                        var detailWithProducts = new List<OrderwithProductVM>();

                        foreach (var detail in orderDetails)
                        {
                            var product = db.ImgProducts.FirstOrDefault(p => p.ProductID == detail.ProductID);

                            detailWithProducts.Add(new OrderwithProductVM
                            {
                                OrderDetail = detail,
                                Product = product
                            });
                        }

                        result.Add(new OrderWithDetailsViewModel
                        {
                            Order = order,
                            OrderDetails = detailWithProducts
                        });
                    }

                    var listTrans = db.TransactStatus.Where(item => item.TransactStatusID != 3).ToList();
                    ViewBag.TransactStatus = listTrans;
                    return View(result);
                }
            }

            return RedirectToAction("Index");
        }


        [HttpPost]
        public JsonResult huyOrder(int? id)
        {
            try
            {
                var tim = db.Orders.Find(id);
                if (tim != null)
                {
                    tim.Deleted = false;
                    tim.TransactStatusID = 4;
                    db.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Không tìm thấy don hang" });
            }
            catch (Exception ex)
            {
                // Trả về lỗi để kiểm tra từ phía client
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}