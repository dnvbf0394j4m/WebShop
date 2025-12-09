using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class OrderWithDetailsViewModel
    {
        public Orders Order { get; set; }
        public List<OrderwithProductVM> OrderDetails { get; set; }

        
    }
}