using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class OrderwithProductVM
    {
        public OrderDetail OrderDetail { get; set; }
        public ImgProducts Product { get; set; }
    }
}