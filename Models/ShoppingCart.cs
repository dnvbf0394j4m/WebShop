using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
   
    public class ShoppingCart
    {
        public List<ShoppingCartItem> items { get; set; }
        public ShoppingCart()
        {
            items = new List<ShoppingCartItem>();
        }
        public void AddCart(ShoppingCartItem item,int quality)
        {
            var check = items.FirstOrDefault(i => i.products.ProductID == item.products.ProductID);
            if (check != null) { 
                check.quality += quality;
                check.TotalPrice = check.price * check.quality;
            }
            else
            {
                items.Add(item);
            }
        }

        public void remove(int id)
        {
            var check = items.FirstOrDefault(i => i.products.ProductID == id);
            if (check != null)
            {
                items.Remove(check);
            }
        }



            public void UpdateQulity(int id, int qulity)
            {
                var check = items.FirstOrDefault(i => i.products.ProductID == id);
                if (check != null)
                {
                    check.quality = qulity;
                    check.TotalPrice = check.quality * check.price;
                }

            }
            
        public decimal GetToTal()
        {
            return items.Sum(item=>item.TotalPrice);
        }

        public void Clear()
        {
            items.Clear();
        }
        }

    public class ShoppingCartItem { 
        public Prodcuts products { get; set; }

        public string ImgProduct {  get; set; }
        public int quality {  get; set; }
        public decimal price { get; set; }
        public decimal TotalPrice {  get; set; }
    }

}