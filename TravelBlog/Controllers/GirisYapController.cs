using System;
using System.Collections.Generic;
using System.Linq;

using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using TravelBlog.Models.Siniflar;

namespace TravelBlog.Controllers
{
    public class GirisYapController : Controller
    {
        // GET: GirisYap
      Context c = new Context();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(Admin ad ) 
        {
         var bilgi= c.Admins.FirstOrDefault(x => x.Kullanici == ad.Kullanici && x.Sifre == ad.Sifre);
            if (bilgi != null)
            {
                FormsAuthentication.SetAuthCookie(bilgi.Kullanici,false);
                Session["Kullanici"] = bilgi.Kullanici;
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                return RedirectToAction("Login", "GirisYap");
            }
        }
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            
            return RedirectToAction("Login", "GirisYap");
        }
    }
}