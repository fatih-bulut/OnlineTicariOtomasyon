using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MVC_ONLINE_TICARI_OTOMASYON.Controllers
{
    [Authorize]
    public class UrunController : Controller
    {
        Context c = new Context();

        // Ürün Listeleme
        public ActionResult Index(string p)
        {
            var urunler = c.Uruns.Include(x => x.Kategori).Where(x => x.Durum == true);

            if (!string.IsNullOrEmpty(p))
            {
                urunler = urunler.Where(y => y.UrunAd.Contains(p));
            }

            return View(urunler.ToList());
        }

        // Yeni Ürün Ekleme (GET)
        [HttpGet]
        public ActionResult YeniUrun()
        {
            List<SelectListItem> deger1 = (from x in c.Kategoris.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.KategoriAd,
                                               Value = x.KategoriID.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;
            return View();
        }

        // Yeni Ürün Ekleme (POST)
        [HttpPost]
        public ActionResult YeniUrun(Urun p)
        {
            p.Durum = true; // yeni eklenen ürün aktif olsun
            c.Uruns.Add(p);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult UrunSil(int id)
        {
            var deger = c.Uruns.Find(id);
            deger.Durum = false;
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult UrunGetir(int id)
        {
            List<SelectListItem> deger1 = (from x in c.Kategoris.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.KategoriAd,
                                               Value = x.KategoriID.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;

            var urundeger = c.Uruns.Find(id);
            return View("UrunGetir", urundeger);
        }
        [HttpPost]
        public ActionResult UrunGuncelle(Urun p, IFormFile UrunGorselFile)
        {
            var urn = c.Uruns.Find(p.Urunid);
            urn.AlisFiyat = p.AlisFiyat;
            urn.Kategoriid = p.Kategoriid;
            urn.Marka = p.Marka;
            urn.SatisFiyat = p.SatisFiyat;
            urn.Stok = p.Stok;
            urn.UrunAd = p.UrunAd;

            // Dosya yükleme işlemi
            if (UrunGorselFile != null && UrunGorselFile.Length > 0)
            {
                // Dosya adını oluştur (güvenli bir isim)
                var dosyaAdi = Path.GetFileNameWithoutExtension(UrunGorselFile.FileName);
                var uzanti = Path.GetExtension(UrunGorselFile.FileName);
                var yeniDosyaAdi = $"{dosyaAdi}_{DateTime.Now.Ticks}{uzanti}";
                
                // Kayıt yolu
                var kayitYolu = Path.Combine("wwwroot", "Image", "urunler");
                var tamYol = Path.Combine(Directory.GetCurrentDirectory(), kayitYolu);
                
                // Klasör yoksa oluştur
                if (!Directory.Exists(tamYol))
                {
                    Directory.CreateDirectory(tamYol);
                }
                
                // Dosyayı kaydet
                var dosyaYolu = Path.Combine(tamYol, yeniDosyaAdi);
                using (var stream = new FileStream(dosyaYolu, FileMode.Create))
                {
                    UrunGorselFile.CopyTo(stream);
                }
                
                // Veritabanına kaydedilecek yol
                urn.UrunGorsel = $"/Image/urunler/{yeniDosyaAdi}";
            }
            else if (!string.IsNullOrEmpty(p.UrunGorsel))
            {
                // Dosya yüklenmemişse mevcut değeri koru
                urn.UrunGorsel = p.UrunGorsel;
            }

            c.SaveChanges();
            return RedirectToAction("Index");
        }

        // Ürün Listesi
        public ActionResult UrunListesi()
        {
            var degerler = c.Uruns.Include(x => x.Kategori).ToList();
            return View(degerler);
        }

        // Satış Yap (GET)
        [HttpGet]
        public ActionResult SatisYap(int id)
        {
            var urun = c.Uruns.Find(id);
            if (urun == null) return NotFound();

            if (urun.Stok <= 0)
            {
                ViewBag.Hata = "Bu ürünün stoku tükenmiştir!";
            }

            List<SelectListItem> deger3 = (from x in c.Personels.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.PersonelAd + " " + x.PersonelSoyad,
                                               Value = x.Personelid.ToString()
                                           }).ToList();
            
            // Müşterileri Listele
            List<SelectListItem> degerCari = (from x in c.Carilers.Where(x => x.Durum == true).ToList()
                                              select new SelectListItem
                                              {
                                                  Text = x.CariAd + " " + x.CariSoyad,
                                                  Value = x.Cariid.ToString()
                                              }).ToList();

            ViewBag.dgr3 = deger3;
            ViewBag.dgrCari = degerCari; // Satış yap sayfasında kullanılacak

            ViewBag.dgr1 = urun.Urunid;
            ViewBag.dgr2 = urun.SatisFiyat; // Fiyat
            ViewBag.UrunAd = urun.UrunAd;   // Ürün Adı da gösterilsin

            return View();
        }

        // Satış Yap (POST)
        [HttpPost]
        public ActionResult SatisYap(SatisHareket p)
        {
            p.Tarih = DateTime.Now;
            
            // Ürünü Bul ve Stok Kontrolü Yap
            var urun = c.Uruns.Find(p.Urunid);
            if (urun != null)
            {
                // Stok Kontrol
                if(urun.Stok >= p.Adet)
                {
                    urun.Stok = (short)(urun.Stok - p.Adet); // Stok düş
                    c.SatisHarekets.Add(p);
                    c.SaveChanges();
                    return RedirectToAction("Index", "Satis");
                }
                else
                {
                     // Stok yetersizse yine de satış sayfasına yönlendir veya hata ver
                     // Şimdilik ürünler sayfasına atalım
                     return RedirectToAction("Index");
                }
            }
            return RedirectToAction("Index");
        }
    }
}
