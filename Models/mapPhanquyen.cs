using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class mapPhanquyen
    {

        public dbMarketEntities1 db =new dbMarketEntities1();

        public List<Roles> Danhsach()
        {
            
            return db.Roles.ToList();
        }

        public bool them(Roles ok)
        {
            if(ok != null)
            {
                db.Roles.Add(ok);
                db.SaveChanges();
                return true;
            }
            return false;
        }

        public Roles Timkiem(int id)
        {
            var find= db.Roles.Find(id);
            if(find != null)
            {
                return find;
            }
            return null;
        }

        public bool Sua(Roles ok)
        {
            var tim= db.Roles.Find(ok.RoleID);
            if(tim != null)
            {
                tim.RoleName = ok.RoleName;
                tim.Description = ok.Description;
                db.SaveChanges();
                return true;

            }
            return false;

        }

        public bool xoa(int id) {
            var tim = db.Roles.Find(id);
            if (tim != null)
            {
                db.Roles.Remove(tim);
                db.SaveChanges();
                return true;

            }
            return false;
        }

        public bool kiemta(int id, string RoleName)
        {
            var timUser= db.Account.Find(id);
            if (timUser.RoleID == 1)
            {
                return true;
            }
            var timRole= db.ChucNang.Count(item=> item.NameChucnang==RoleName & item.id== timUser.RoleID);
            if(timRole > 0)
            {
                return true;
            }
            return false ;
        }
    }
}