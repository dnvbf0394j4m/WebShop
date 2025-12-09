using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.App_Start
{
    public class RoleConfig : AuthorizeAttribute
    {
        public string tenchucnang {  get; set; }
        public string chucnang { get; set; }
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var user = SesionConfig.GetUser();
            if (user == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(
                        new
                        {
                            Controller = "Home",
                            Action = "Login",
                            area = "Admin"
                        }));
                return;
            }

            //check quyen
            if (string.IsNullOrEmpty(tenchucnang) == false) { 
                
                var check=new mapPhanquyen().kiemta(user.AccountID,tenchucnang);
                if(check== false)
                {
                    filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(
                        new
                        {
                            Controller = "Home",
                            Action = "Loiquanquyen",
                            area = "Admin"
                        }));
                    return;

                }
            
            }
            return;

        }


    }
}