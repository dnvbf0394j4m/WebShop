using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class CartItem
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string ImgProduct { get; set; }
        public string Categories {  get; set; }

        public int Discount {  get; set; }
        public double Price { get; set; }
        public int mount { get; set; }
        public double TotalPrice => Price * mount;
      
    }
}