using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.App_Start;
using System.IO;

namespace WebApplication1.Areas.Admin.Controllers
{
    public class TinTucController : Controller
    {
        // GET: Admin/TinTuc
        
        mapTinTuc map=new mapTinTuc();  

        dbMarketEntities1 db=new dbMarketEntities1();
        [RoleConfig(tenchucnang ="ok")]
        public ActionResult Danhsach()
        {
            var list=map.Danhsach();
            return View(list);
        }
        public ActionResult themmoi()
        {
            return View(new TinTuc() { NgayDang= DateTime.Now});
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult themmoi(TinTuc pr, HttpPostedFileBase file)
        {
            
            if (!ModelState.IsValid)
            {
                return View(pr);
            }

           
            if (file == null || file.ContentLength <= 0)
            {
                ModelState.AddModelError("UrlHinhAnh", "Vui lòng chọn hình ảnh");
                return View(pr);
            }

            string path = "/data/";
            string filename = Path.GetFileName(file.FileName); 
            string rootpath = Server.MapPath(path);

            // Tạo thư mục nếu chưa có
            if (!Directory.Exists(rootpath))
            {
                Directory.CreateDirectory(rootpath);
            }

            string savePath = Path.Combine(rootpath, filename);
            file.SaveAs(savePath);

            // Gán đường dẫn lưu vào model
            pr.UrlHinhAnh = path + filename;

            // Thêm bài viết mới
            db.TinTuc.Add(pr);
            db.SaveChanges();

            return RedirectToAction("Danhsach");
        }


        public ActionResult Chinhsua(int? id)
        {
            var tim = map.chitiet(id??0);

            if (tim!=null)
            {
                return View(tim);
            }
            return RedirectToAction("Danhsach");
            
        }

        [HttpPost]
        public ActionResult Chinhsua(TinTuc tt)
        {
            if (!ModelState.IsValid)
            {
               
                
                return View(tt);
            }

            var reul = map.chinhsua(tt);
            if (reul)
            {
                return RedirectToAction("DanhSach");
            }

            return View(tt);

        }

        public ActionResult ChiTiet(int? id)
        {
            var tim = map.chitiet(id ?? 0);

            if (tim != null)
            {
                return View(tim);
            }
            return RedirectToAction("Danhsach");
        }

        [HttpPost]

        public JsonResult xoatintuc(int id)
        {
            try
            {
                var tim = db.TinTuc.Find(id);
                if (tim != null)
                {
                    db.TinTuc.Remove(tim);
                    db.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
            }
            catch (Exception ex)
            {
                // Trả về lỗi để kiểm tra từ phía client
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}