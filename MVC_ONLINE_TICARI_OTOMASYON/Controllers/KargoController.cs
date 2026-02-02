using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;

namespace MVC_ONLINE_TICARI_OTOMASYON.Controllers
{
    [Authorize]
    public class KargoController : Controller
    {
        Context c = new Context();

        public ActionResult Index(string p)
        {
            var kargolar = from x in c.KargoDetays select x;
            if (!string.IsNullOrEmpty(p))
            {
                kargolar = kargolar.Where(y => y.TakipKodu.Contains(p));
            }
            return View(kargolar.ToList());
        }

        [HttpGet]
        public ActionResult YeniKargo()
        {
            Random rnd = new Random();
            string[] karakterler = { "A", "B", "C", "D", "E", "F", "G", "H", "K" };
            int k1, k2, k3;
            k1 = rnd.Next(0, karakterler.Length);
            k2 = rnd.Next(0, karakterler.Length);
            k3 = rnd.Next(0, karakterler.Length);
            int s1, s2, s3;
            s1 = rnd.Next(100, 1000);
            s2 = rnd.Next(10, 99);
            s3 = rnd.Next(10, 99);
            string kod = s1.ToString() + karakterler[k1] + s2.ToString() + karakterler[k2] + s3.ToString() + karakterler[k3];
            ViewBag.TakipKod = kod;

            List<SelectListItem> deger1 = (from x in c.Carilers.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.CariAd + " " + x.CariSoyad,
                                               Value = x.Cariid.ToString()
                                           }).ToList();
            ViewBag.Musteriler = deger1;

            return View();
        }

        [HttpPost]
        public ActionResult YeniKargo(KargoDetay d)
        {
            c.KargoDetays.Add(d);
            try
            {
                c.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // EF Core hatası yakalama
                ViewBag.Hata = "Kayıt sırasında bir hata oluştu: " + ex.Message;
                return View(d);
            }
        }

        public ActionResult KargoTakip(string id)
        {
            var degerler = c.KargoTakips.Where(x => x.TakipKodu == id).ToList();
            return View(degerler);
        }

        // --- Yeni Admin Fonksiyonları ---

        [HttpGet]
        public ActionResult KargoDetay(int id)
        {
            var kargo = c.KargoDetays.Find(id);
            if (kargo == null) return NotFound();

            var hareketler = c.KargoTakips.Where(x => x.TakipKodu == kargo.TakipKodu).OrderByDescending(z => z.TarihZaman).ToList();

            ViewBag.Kargo = kargo;
            return View(hareketler);
        }

        [HttpPost]
        public ActionResult HareketEkle(string TakipKodu, string Aciklama)
        {
            KargoTakip t = new KargoTakip();
            t.TakipKodu = TakipKodu;
            t.Aciklama = Aciklama;
            t.TarihZaman = DateTime.Now;
            c.KargoTakips.Add(t);
            c.SaveChanges();

            var kargo = c.KargoDetays.FirstOrDefault(x => x.TakipKodu == TakipKodu);
            if (kargo != null) return RedirectToAction("KargoDetay", new { id = kargo.KargoDetayid });

            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult KargoGuncelle(int id)
        {
            var kargo = c.KargoDetays.Find(id);
            if (kargo == null) return NotFound();
            return View(kargo);
        }

        [HttpPost]
        public ActionResult KargoGuncelle(KargoDetay k)
        {
            var kargo = c.KargoDetays.Find(k.KargoDetayid); // Id'den bul
            if (kargo != null)
            {
                kargo.Aciklama = k.Aciklama;
                kargo.Personel = k.Personel;
                kargo.Alici = k.Alici;
                kargo.Durum = k.Durum;
                // Tarih ve TakipKodu genelde sabit kalır ama gerekirse güncellenir
                c.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public JsonResult GetMusteriSatislari(int musteriId)
        {
            // Zaten kargoya verilmiş satışları bul
            var kargoluSatisIds = c.KargoDetays
                .Where(k => k.SatisId != null)
                .Select(k => k.SatisId.Value)
                .ToList();

            // Müşterinin kargolanmamış satışlarını bul
            var satislar = c.SatisHarekets
                .Include(x => x.Urun)
                .Where(x => x.Cariid == musteriId)
                .ToList() // Client-side evaluation gerekebilir karmaşık querylerde, o yüzden ToList
                .Where(x => !kargoluSatisIds.Contains(x.Satisid))
                .Select(x => new
                {
                    satisId = x.Satisid,
                    urunAd = x.Urun != null ? x.Urun.UrunAd : "Silinmiş Ürün",
                    adet = x.Adet,
                    tarih = x.Tarih,
                    tutar = x.ToplamTutar
                })
                .OrderByDescending(x => x.tarih)
                .ToList();

            return Json(satislar);
        }
    }
}
