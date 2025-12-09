using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class mapDonHang
    {
        dbMarketEntities1 db =new dbMarketEntities1();
        public List<Orders> Danhsach()
        {
           
            var donHangs = db.Orders
    .OrderByDescending(d => d.TransactStatusID == 1)
    .ThenBy(d => d.OrderDate)
    .ToList();

            return donHangs;

        }

        public Orders Chitiet(int id)
        {
            var find=db.Orders.Find(id);
            return find;
        }

        //public bool update(Orders orders) { 
            
        //}


    }
}