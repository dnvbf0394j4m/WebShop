using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.Extensions;
using System.Web.SessionState;
using Newtonsoft.Json.Linq;
using System.Net.Mail;
using System.Configuration;
using WebApplication1.Models.Payment;




namespace WebApplication1.Controllers
{
    public class ShoppingCartController : Controller
    {

        public List<CartItem> Giohang
        {
            get
            {
                var cart = Session.GetObject<List<CartItem>>("giohang");
                if (cart == null)
                {
                    cart = new List<CartItem>();
                    Session.SetObject("giohang", cart);
                }
                return cart;
            }
            set
            {
                Session.SetObject("giohang", value);
            }
        }


        // GET: ShoppingCart4
        dbMarketEntities1 db = new dbMarketEntities1();
        public ActionResult Index()
        {
            var giohang=Giohang;
            return View(giohang);
        }

        [HttpPost]
        public JsonResult AddCart(int id, int? quantity)
        {
            try
            {
               
                List<CartItem> giohang = Giohang;

               
                CartItem item = giohang.FirstOrDefault(i => i.ProductID == id);

                if (item != null)
                {
                   
                    item.mount += quantity ?? 1;
                }
                else
                {
                    
                    var product = db.Prodcuts.Find(id);
                    if (product == null)
                        return Json(new { success = false, message = "Sản phẩm không tồn tại" });

                    if (product.uniStock <= 0)
                    {
                        return Json(new { success = false, message = "Sản phẩm không tồn tại" });
                    }
                    var anh= db.ImgProducts.ToList();
                    item = new CartItem
                    {
                        ProductID = product.ProductID,
                        Name = product.ProductName,
                        Discount=product.Discount??0,



                        Price = product.Price ?? 0,
                        mount = quantity ?? 1
                    };

                    item.ImgProduct = anh.Where(i=>i.ProductID==id && i.IsPrimary==true).Select(i => i.UrlImg).FirstOrDefault();
                    var Cat=db.Categories.ToList();
                    item.Categories = Cat.Where(a => a.CatID == product.CatID).Select(ok=>ok.CatName).FirstOrDefault() ;

                    giohang.Add(item);
                }

                // Lưu lại vào session
                Session.SetObject("giohang",giohang);
               

                return Json(new { success = true,
                    product = new
                    {
                        id = item.ProductID,
                        name = item.Name,
                        image = item.ImgProduct,
                        price = item.Price,
                        quantity = item.mount
                    },
                    totalQuantity = giohang.Sum(i => i.mount),
                    totalPrice = giohang.Sum(i => i.mount * i.Price)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UpdateCart(int id,int? mount) {
            var cart = Session.GetObject<List<CartItem>>("giohang");
            try
            {
               
                if (cart != null)
                {
                    CartItem item = cart.SingleOrDefault(p => p.ProductID == id);
                    if (item != null && mount.HasValue) { 
                        item.mount=mount.Value;
                    }
                    Session.SetObject("giohang", cart);
                   
                }
                
                 return Json(new { success = true });
            }
            catch (Exception ex) { 
                return Json(new { success = false,message = ex.Message});
            
            }
       
            
            
            
            
         }

        [HttpPost]
        public JsonResult DeleteCart(int id)
        {
            var cart = Session.GetObject<List<CartItem>>("giohang");
            try
            {

                if (cart != null)
                {
                    CartItem item = cart.SingleOrDefault(p => p.ProductID == id);
                    if (item != null )
                    {
                        cart.Remove(item);
                    }
                    Session.SetObject("giohang", cart);

                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });

            }





        }


        [HttpGet]
        public JsonResult GetCart()
        {
            try
            {
                var cart = Session.GetObject<List<CartItem>>("giohang") ?? new List<CartItem>();

                var result = cart.Select(item => new
                {
                    id = item.ProductID,
                    name = item.Name,
                    image = item.ImgProduct,
                    price = item.Price.ToString("N0"),
                    quantity = item.mount
                });

                var totalQuantity = cart.Sum(i => i.mount);
                var totalPrice = cart.Sum(i => i.mount * i.Price).ToString("N0");

                return Json(new
                {
                    success = true,
                    items = result,
                    totalQuantity = totalQuantity,
                    totalPrice = totalPrice
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetnumberCart()
        {
            try
            {
                var cart = Session.GetObject<List<CartItem>>("giohang") ?? new List<CartItem>();

                

                var totalQuantity = cart.Sum(i => i.mount);
                

                return Json(new
                {
                    success = true,
                   
                    totalQuantity = totalQuantity,
                    
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }


        public ActionResult Checkout()
        {
            HttpCookie user = Request.Cookies["UserLogin"];
            if (user != null)
            {
                var ok = Convert.ToInt32(user["UserID"]);
                var timkiem = db.Customers.Find(ok);
                ViewBag.Location = db.Locations.Where(item => item.Levels == 1).ToList();
               ViewBag.findistrict=db.Locations.Where(item=>item.Levels==2 && item.ParentCode == timkiem.LocationID).ToList();
               ViewBag.findWard=db.Locations.Where(item=>item.Levels==3 && item.ParentCode == timkiem.District).ToList();
                var giohang = Giohang;

                ViewBag.Giohang = giohang;
                OderView oder = new OderView();
                oder.Id=timkiem.CustomerID;
                oder.FullName = timkiem.FullName;
                oder.Email = timkiem.Email;
                oder.Phone = timkiem.Phone;
                oder.Address = timkiem.Address;
                var FindLocation = db.Locations.Where(item =>  timkiem.LocationID==item.LocationID && item.Levels == 1).FirstOrDefault();
                
                if(FindLocation != null)
                {
                    oder.Location = FindLocation.Name;
                }

                


                var FindDistrict = db.Locations.Where(item => timkiem.District == item.LocationID && item.Levels == 2).FirstOrDefault();

                if (FindDistrict != null)
                {
                    oder.district = FindDistrict.Name;
                }
                
                var FindWard = db.Locations.Where(item => timkiem.Ward == item.LocationID && item.Levels == 3).FirstOrDefault();
                if (FindWard != null)
                {
                    oder.ward = FindWard.Name;
                }
                

                return View(oder);
            }
            return RedirectToAction("Index", "Home");
        }

       


        [HttpPost]
        public ActionResult Checkout(OderView order, int PaymentVN, int Paymentmethod)
        {
            if (!ModelState.IsValid)
            {
                HttpCookie customer1 = Request.Cookies["UserLogin"];
                if (customer1 != null)
                {
                    var userId1 = Convert.ToInt32(customer1["UserID"]);
                    var user = db.Customers.Find(userId1);
                    ViewBag.Location = db.Locations.Where(item => item.Levels == 1).ToList();
                    ViewBag.findDistrict = db.Locations.Where(item => item.Levels == 2 && item.ParentCode == user.LocationID).ToList();
                    ViewBag.findWard = db.Locations.Where(item => item.Levels == 3 && item.ParentCode == user.District).ToList();
                    ViewBag.Giohang = Session["giohang"] as List<CartItem>;
                }
                return View(order);
            }

            HttpCookie userCookie = Request.Cookies["UserLogin"];
            if (userCookie == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = Convert.ToInt32(userCookie["UserID"]);
            var customer = db.Customers.Find(userId);

            customer.FullName = order.FullName;
            customer.Email = order.Email;
            customer.Phone = order.Phone;

            var findLocation = db.Locations.FirstOrDefault(item => item.Name == order.Location && item.Levels == 1);
            if (findLocation != null)
            {
                customer.LocationID = findLocation.LocationID;
            }

            var findDistrict = db.Locations.FirstOrDefault(item => item.Name == order.district && item.Levels == 2);
            if (findDistrict != null)
            {
                customer.District = findDistrict.LocationID;
            }

            var findWard = db.Locations.FirstOrDefault(item => item.Name == order.ward && item.Levels == 3);
            if (findWard != null)
            {
                customer.Ward = findWard.LocationID;
            }

            customer.Address = order.Address;
            db.SaveChanges();

            var giohang = Giohang;
            if (giohang != null )
            {
                Orders hoadon = new Orders
                {
                    CustomerID = customer.CustomerID,
                    OrderDate = DateTime.Now,
                    TransactStatusID = 1,
                    Deleted = false,
                    Paid = false,
                    Note = order.note,
                    Address = order.Address,
                    City = order.Location,
                    District = order.district,
                    Ward = order.ward,
                    PaymentVN=PaymentVN,
                    Paymentmethod=Paymentmethod,
                    TotalPrice = giohang.Sum(item => item.Price * item.mount)
                };
                db.Orders.Add(hoadon);
                db.SaveChanges();

                foreach (var item in giohang)
                {
                    OrderDetail detail = new OrderDetail
                    {
                        OrderID = hoadon.OrderID,
                        ProductID = item.ProductID,
                        Qualiti = item.mount,
                        Discount = item.Discount,
                        Total = (item.Price * item.mount)
                    };

                    var product = db.Prodcuts.Find(item.ProductID);
                    if (product != null)
                    {
                        detail.ProductName = product.ProductName;
                        detail.Price = product.Price;

                        //cap nhat so luong product
                        product.uniStock= product.uniStock - item.mount;
                    }

                    db.OrderDetail.Add(detail);
                }
                db.SaveChanges();

                try
                {
                    string invoiceHtml = $"<h2>Hóa đơn mua hàng</h2>" +
                        $"<p>Khách hàng: {customer.FullName}</p>" +
                        $"<p>Địa chỉ: {order.Address}, {order.ward}, {order.district}, {order.Location}</p>" +
                        $"<p>Ngày đặt hàng: {hoadon.OrderDate}</p>" +
                        $"<table border='1' cellpadding='5' cellspacing='0' style='border-collapse:collapse;'>" +
                        $"<tr><th>Sản phẩm</th><th>Số lượng</th><th>Đơn giá</th><th>Thành tiền</th></tr>";

                    foreach (var item in giohang)
                    {
                        invoiceHtml += $"<tr>" +
                            $"<td>{item.Name}</td>" +
                            $"<td>{item.mount}</td>" +
                            $"<td>{item.Price:N0}</td>" +
                            $"<td>{(item.Price * item.mount):N0}</td>" +
                            $"</tr>";
                    }

                    invoiceHtml += $"</table>" +
                        $"<h3>Tổng tiền: {hoadon.TotalPrice:N0} đ</h3>";

                    MailMessage mail = new MailMessage();
                    mail.To.Add(customer.Email);
                    mail.From = new MailAddress("doanvanlong2x2@gmail.com", "Đồ Gia dụng");
                    mail.Subject = "Xác nhận đơn hàng #" + hoadon.OrderID;
                    mail.Body = invoiceHtml;
                    mail.IsBodyHtml = true;

                    SmtpClient smtp = new SmtpClient();
                    smtp.Send(mail);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Lỗi gửi mail: {ex.Message}");
                }

                Session.Remove("giohang");
                if (order.Paymentmethod == 2)
                {
                    int? tmp=hoadon.PaymentVN;

                    int tmpValue = tmp ?? 0; // Nếu tmp == null thì gán 0
                    var url = UrlPayment(tmpValue, hoadon.OrderID);

                    return Redirect(url);
                }

                return RedirectToAction("OrderSuccess", "ShoppingCart", new { orderId = hoadon.OrderID });
            }

            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public ActionResult VNPayReturn()
        {
            if (Request.QueryString.Count > 0)
            {
                string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"]; //Chuoi bi mat
                var vnpayData = Request.QueryString;
                VnPayLibrary vnpay = new VnPayLibrary();

                foreach (string s in vnpayData)
                {
                    if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_"))
                    {
                        vnpay.AddResponseData(s, vnpayData[s]);
                    }
                }
                string orderCode = Convert.ToString(vnpay.GetResponseData("vnp_TxnRef"));
                long vnpayTranId = Convert.ToInt64(vnpay.GetResponseData("vnp_TransactionNo"));
                string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
                string vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
                String vnp_SecureHash = Request.QueryString["vnp_SecureHash"];
                String TerminalID = Request.QueryString["vnp_TmnCode"];
                long vnp_Amount = Convert.ToInt64(vnpay.GetResponseData("vnp_Amount")) / 100;
                String bankCode = Request.QueryString["vnp_BankCode"];

                bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret);
                if (checkSignature)
                {
                    if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                    {
                        var itemOrder = db.Orders.FirstOrDefault(x => x.OrderID.ToString() == orderCode);
                        if (itemOrder != null)
                        {
                            itemOrder.TransactStatusID = 2;//đã thanh toán
                            db.SaveChanges();
                        }
                        //Thanh toan thanh cong
                        ViewBag.InnerText = "Giao dịch được thực hiện thành công. Cảm ơn quý khách đã sử dụng dịch vụ";
                        //log.InfoFormat("Thanh toan thanh cong, OrderId={0}, VNPAY TranId={1}", orderId, vnpayTranId);
                    }
                    else
                    {
                        //Thanh toan khong thanh cong. Ma loi: vnp_ResponseCode
                        ViewBag.InnerText = "Có lỗi xảy ra trong quá trình xử lý.Mã lỗi: " + vnp_ResponseCode;
                        //log.InfoFormat("Thanh toan loi, OrderId={0}, VNPAY TranId={1},ResponseCode={2}", orderId, vnpayTranId, vnp_ResponseCode);
                    }
                    //displayTmnCode.InnerText = "Mã Website (Terminal ID):" + TerminalID;
                    //displayTxnRef.InnerText = "Mã giao dịch thanh toán:" + orderId.ToString();
                    //displayVnpayTranNo.InnerText = "Mã giao dịch tại VNPAY:" + vnpayTranId.ToString();
                    ViewBag.ThanhToanThanhCong = "Số tiền thanh toán (VND):" + vnp_Amount.ToString();
                    //displayBankCode.InnerText = "Ngân hàng thanh toán:" + bankCode;
                }
            }
            //string check = UrlPayment(0, "DH5132306185");
            return View();

        }
     

        [HttpGet]
        public ActionResult OrderSuccess(int? orderId)
        {
            if (orderId == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var order = db.Orders.Find(orderId);
            if (order == null)
            {
                return RedirectToAction("Index", "Home");
            }
            // Kiểm tra trạng thái thanh toán - chỉ cho phép vào nếu đã thanh toán
            if (order.Paid != true) // hoặc !order.IsPaid nếu dùng bool
            {
                return RedirectToAction("Index", "Home");
            }


            ViewBag.Order = order;
            return View();
        }


        public string UrlPayment(int TypePaymentVN, int orderCode)
        {
            var urlPayment = "";
            var order = db.Orders.FirstOrDefault(x => x.OrderID == orderCode);
            //Get Config Info
            string vnp_Returnurl = ConfigurationManager.AppSettings["vnp_Returnurl"]; //URL nhan ket qua tra ve 
            string vnp_Url = ConfigurationManager.AppSettings["vnp_Url"]; //URL thanh toan cua VNPAY 
            string vnp_TmnCode = ConfigurationManager.AppSettings["vnp_TmnCode"]; //Ma định danh merchant kết nối (Terminal Id)
            string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"]; //Secret Key

            //Build URL for VNPAY
            VnPayLibrary vnpay = new VnPayLibrary();
            var Price = (long)order.TotalPrice * 100;
            vnpay.AddRequestData("vnp_Version", VnPayLibrary.VERSION);
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);
            vnpay.AddRequestData("vnp_Amount", Price.ToString()); //Số tiền thanh toán. Số tiền không mang các ký tự phân tách thập phân, phần nghìn, ký tự tiền tệ. Để gửi số tiền thanh toán là 100,000 VND (một trăm nghìn VNĐ) thì merchant cần nhân thêm 100 lần (khử phần thập phân), sau đó gửi sang VNPAY là: 10000000
            if (TypePaymentVN == 1)
            {
                vnpay.AddRequestData("vnp_BankCode", "VNPAYQR");
            }
            else if (TypePaymentVN == 2)
            {
                vnpay.AddRequestData("vnp_BankCode", "VNBANK");
            }
            else if (TypePaymentVN == 3)
            {
                vnpay.AddRequestData("vnp_BankCode", "INTCARD");
            }

            vnpay.AddRequestData("vnp_CreateDate", order.OrderDate?.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_IpAddr", Utils.GetIpAddress());
            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", "Thanh toán đơn hàng :" + order.OrderID);
            vnpay.AddRequestData("vnp_OrderType", "other"); //default value: other

            vnpay.AddRequestData("vnp_ReturnUrl", vnp_Returnurl);
            vnpay.AddRequestData("vnp_TxnRef", order.OrderID.ToString()); // Mã tham chiếu của giao dịch tại hệ thống của merchant. Mã này là duy nhất dùng để phân biệt các đơn hàng gửi sang VNPAY. Không được trùng lặp trong ngày

            //Add Params of 2.1.0 Version
            //Billing

            urlPayment = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);
            //log.InfoFormat("VNPAY URL: {0}", paymentUrl);
            return urlPayment;
        }


    }
}