using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MVC_ONLINE_TICARI_OTOMASYON.Controllers
{
    [Authorize]
    public class GiderController : Controller
    {
        Context c = new Context();

        public ActionResult Index()
        {
            var degerler = c.Giders.OrderByDescending(x => x.Giderid).ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult GiderEkle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GiderEkle(Gider g)
        {
            g.Tarih = DateTime.Now;
            c.Giders.Add(g);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult GiderGetir(int id)
        {
            var gider = c.Giders.Find(id);
            return View("GiderGetir", gider);
        }

        public ActionResult GiderGuncelle(Gider g)
        {
            var gider = c.Giders.Find(g.Giderid);
            gider.Aciklama = g.Aciklama;
            gider.Tarih = g.Tarih;
            gider.Tutar = g.Tutar;
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        
        public ActionResult GiderSil(int id)
        {
            var deger = c.Giders.Find(id);
            c.Giders.Remove(deger);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
