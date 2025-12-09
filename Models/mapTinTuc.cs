using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebApplication1.Models;
namespace WebApplication1.Models
{
    public class mapTinTuc

    {
        dbMarketEntities1 db= new dbMarketEntities1();
        public List<TinTuc> Danhsach()
        {
            return db.TinTuc.ToList(); 
        }

        public bool themmoi(TinTuc tt)
        {
            if (tt != null)
            {
                db.TinTuc.Add(tt);
                db.SaveChanges();
                return true;
            }
            return false;
       
        } 

        public TinTuc chitiet(int id)
        {
            var tim= db.TinTuc.Find(id);
            return tim;
        }

        public bool chinhsua(TinTuc tt) {
            if (tt != null)
            {
                var tim = db.TinTuc.Find(tt.IDTinTuc);
                tim.UrlHinhAnh = tt.UrlHinhAnh;
                tim.NgayDang = tt.NgayDang;
                tim.NoiDung = tt.NoiDung;
                tim.Title = tt.Title;
                db.SaveChanges();
                return true;
            }
            return false ;

        }

    }
}