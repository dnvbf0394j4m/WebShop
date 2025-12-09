using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebApplication1.Models;
namespace WebApplication1.Models
{
    public class mapProDucts
    {

        dbMarketEntities1 db = new dbMarketEntities1();
        public List<Prodcuts> Danhsach()
        {
            return db.Prodcuts.ToList();
        }

        public bool themmoi(Prodcuts tt)
        {
            if (tt != null)
            {
                db.Prodcuts.Add(tt);
                db.SaveChanges();
                return true;
            }
            return false;

        }

        public Prodcuts chitiet(int id)
        {
            var tim = db.Prodcuts.Find(id);
            return tim;
        }

        public void chinhsua(Prodcuts tt)
        {
            if (tt != null)
            {
                var tim = db.Prodcuts.Find(tt.ProductID);
                tim.ProductName= tt.ProductName;
                tim.ShortDesc= tt.ShortDesc;
                tim.Description= tt.Description;
                tim.CatID= tt.CatID;
                tim.Price= tt.Price;
                tim.Discount= tt.Discount;
                tim.Thumb= tt.Thumb;
                
                tim.DateMotified= tt.DateMotified;
                tim.Bestseller= tt.Bestseller;
                tim.Homeflag= tt.Homeflag;
                tim.Active= tt.Active;
                tim.Tags= tt.Tags;
                tim.Title= tt.Title;
                tim.Alias= tt.Alias;
                tim.MetaDesc= tt.MetaDesc;
                tim.uniStock= tt.uniStock;
                tim.DateMotified = DateTime.Now;
                db.SaveChanges();
                
            }
           

        }

    }
}
