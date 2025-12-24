using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelBlog.Models.Siniflar;

namespace TravelBlog.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        Context c = new Context();
        [Authorize]
        public ActionResult Index()
        {
            var degerler = c.Blogs.ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult YeniBlog()
        {
            return View();
        }
        [HttpPost]
        public ActionResult YeniBlog(Blog p)
        {
            c.Blogs.Add(p);
            c.SaveChanges();

            return RedirectToAction("Index");
        }
        public ActionResult BlogSil(int id)
        {
            var blog = c.Blogs.Find(id);
            c.Blogs.Remove(blog);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult BlogGetir(int id)
        {
            var blg = c.Blogs.Find(id);
            return View("BlogGetir", blg);
        }
        public ActionResult BlogGuncelle(Blog p)
        {
            var blg = c.Blogs.Find(p.ID);
            blg.Baslik = p.Baslik;
            blg.Aciklama = p.Aciklama;
            blg.Tarih = p.Tarih;
            blg.BlogImage = p.BlogImage;
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult YorumListesi()
        {
            var yorumlar = c.Yorumlars.ToList();
            return View(yorumlar);
        }
        public ActionResult YorumSil(int id)
        {
            var yorum = c.Yorumlars.Find(id);
            c.Yorumlars.Remove(yorum);
            c.SaveChanges();
            return RedirectToAction("YorumListesi");
        }
        public ActionResult YorumGetir(int id)
        {
            var yrm = c.Yorumlars.Find(id);
            return View("YorumGetir", yrm);
        }
        public ActionResult YorumGuncelle(Yorumlar p)
        {
            var yrm = c.Yorumlars.Find(p.ID);
            yrm.KullaniciAdi = p.KullaniciAdi;
            yrm.Mail = p.Mail;
            yrm.Yorum = p.Yorum;
            c.SaveChanges();
            return RedirectToAction("YorumListesi");
        }
    }
}