    using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

//using System.Web.UI.WebControls;
using WebApplication1.Models;
namespace WebApplication1.App_Start
{
    public static class SesionConfig
    {
        public static void SetUser(Account user)
        {
            HttpContext.Current.Session["user"] = user;
        }

        public static Account GetUser()
        {
            return (Account)HttpContext.Current.Session["user"];
        }
    }
}