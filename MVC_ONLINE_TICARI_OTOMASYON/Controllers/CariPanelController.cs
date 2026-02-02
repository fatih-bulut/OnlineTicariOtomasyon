using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace MVC_ONLINE_TICARI_OTOMASYON.Controllers
{
    public class CariPanelController : Controller
    {
        Context c = new Context();
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CariPanelController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        [Authorize]
        public ActionResult Index()
        {
            var mail = (string)HttpContext.Session.GetString("CariMail");
            var degerler = c.mesajlars.Where(x => x.Alici == mail).ToList();
            ViewBag.m = mail;

            var mailid = c.Carilers.Where(x => x.CariMail == mail).Select(y => y.Cariid).FirstOrDefault();
            ViewBag.mid = mailid;

            var toplamsatis = c.SatisHarekets.Where(x => x.Cariid == mailid).Count();
            ViewBag.toplamsatis = toplamsatis;

            var toplamtutar = c.SatisHarekets
                .Where(x => x.Cariid == mailid)
                .Sum(y => (decimal?)y.ToplamTutar) ?? 0;
            ViewBag.toplamtutar = toplamtutar;

            var toplamurunsayisi = c.SatisHarekets
                .Where(x => x.Cariid == mailid)
                .Sum(y => (int?)y.Adet) ?? 0;
            ViewBag.toplamurunsayisi = toplamurunsayisi;

            var adsoyad = c.Carilers
                .Where(x => x.CariMail == mail)
                .Select(y => y.CariAd + " " + y.CariSoyad)
                .FirstOrDefault();
            ViewBag.adsoyad = adsoyad;

            var sehir = c.Carilers
                .Where(x => x.CariMail == mail)
                .Select(y => y.CariSehir)
                .FirstOrDefault();
            ViewBag.sehir = sehir;

            var profilFoto = c.Carilers
                .Where(x => x.CariMail == mail)
                .Select(y => y.ProfilFoto)
                .FirstOrDefault();
            ViewBag.profilFoto = profilFoto;

            return View(degerler);
        }

        [Authorize]
        public ActionResult Siparislerim()
        {
            var mail = (string)HttpContext.Session.GetString("CariMail");
            var id = c.Carilers.Where(x => x.CariMail == mail).Select(y => y.Cariid).FirstOrDefault();
            var degerler = c.SatisHarekets
                .Include(x => x.Urun)
                .Where(x => x.Cariid == id)
                .ToList();
            return View(degerler);
        }

        public ActionResult GelenMesajlar()
        {
            var mail = (string)HttpContext.Session.GetString("CariMail");
            var mesajlar = c.mesajlars.Where(x => x.Alici == mail)
                .OrderByDescending(x => x.MesajID).ToList();

            var gelensayisi = c.mesajlars.Count(x => x.Alici == mail).ToString();
            ViewBag.d1 = gelensayisi;

            var gidensayisi = c.mesajlars.Count(x => x.Gonderici == mail).ToString();
            ViewBag.d2 = gidensayisi;

            return View(mesajlar);
        }

        public ActionResult GidenMesajlar()
        {
            var mail = (string)HttpContext.Session.GetString("CariMail");
            var mesajlar = c.mesajlars.Where(x => x.Gonderici == mail)
                .OrderByDescending(z => z.MesajID).ToList();

            var gidensayisi = c.mesajlars.Count(x => x.Gonderici == mail).ToString();
            ViewBag.d2 = gidensayisi;

            var gelensayisi = c.mesajlars.Count(x => x.Alici == mail).ToString();
            ViewBag.d1 = gelensayisi;

            return View(mesajlar);
        }

        public ActionResult MesajDetay(int id)
        {
            var degerler = c.mesajlars.Where(x => x.MesajID == id).ToList();
            var mail = (string)HttpContext.Session.GetString("CariMail");

            var gelensayisi = c.mesajlars.Count(x => x.Alici == mail).ToString();
            ViewBag.d1 = gelensayisi;

            var gidensayisi = c.mesajlars.Count(x => x.Gonderici == mail).ToString();
            ViewBag.d2 = gidensayisi;

            return View(degerler);
        }

        [HttpGet]
        public ActionResult YeniMesaj()
        {
            var mail = (string)HttpContext.Session.GetString("CariMail");

            var gelensayisi = c.mesajlars.Count(x => x.Alici == mail).ToString();
            ViewBag.d1 = gelensayisi;

            var gidensayisi = c.mesajlars.Count(x => x.Gonderici == mail).ToString();
            ViewBag.d2 = gidensayisi;

            return View();
        }

        [HttpPost]
        public ActionResult YeniMesaj(Mesajlar m)
        {
            var mail = (string)HttpContext.Session.GetString("CariMail");
            m.Tarih = DateTime.Parse(DateTime.Now.ToShortDateString());
            m.Gonderici = mail;
            c.mesajlars.Add(m);
            c.SaveChanges();
            return View();
        }

        public PartialViewResult Partial1()
        {
            var mail = (string)HttpContext.Session.GetString("CariMail");
            var id = c.Carilers.Where(x => x.CariMail == mail).Select(y => y.Cariid).FirstOrDefault();
            var caribul = c.Carilers.Find(id);
            return PartialView("Partial1", caribul);
        }

        public PartialViewResult Partial2()
        {
            var veriler = c.mesajlars.Where(x => x.Gonderici == "admin").ToList();
            return PartialView(veriler);
        }

        [HttpPost]
        public ActionResult CariBilgiGuncelle(Cariler cr)
        {
            var cari = c.Carilers.Find(cr.Cariid);
            if (cari == null) return NotFound();

            cari.CariAd = cr.CariAd;
            cari.CariSoyad = cr.CariSoyad;
            cari.CariMail = cr.CariMail;
            cari.CariSehir = cr.CariSehir;

            if (!string.IsNullOrWhiteSpace(cr.CariSifre))
            {
                cari.CariSifre = cr.CariSifre;
            }

            c.SaveChanges();
            
            TempData["Basari"] = "Profil bilgileriniz başarıyla güncellendi!";
            return RedirectToAction("Profilim");
        }

        [HttpGet]
        public ActionResult Profilim()
        {
            var mail = HttpContext.Session.GetString("CariMail");
            if (string.IsNullOrEmpty(mail))
            {
                return RedirectToAction("Index", "Login");
            }

            var cari = c.Carilers.FirstOrDefault(x => x.CariMail == mail);
            if (cari == null)
            {
                return RedirectToAction("Index", "Login");
            }

            return View(cari);
        }

        [HttpPost]
        public async Task<ActionResult> ProfilFotoGuncelle(IFormFile profilFoto)
        {
            var mail = HttpContext.Session.GetString("CariMail");
            if (string.IsNullOrEmpty(mail))
            {
                return Json(new { success = false, message = "Oturum bulunamadı" });
            }

            var cari = c.Carilers.FirstOrDefault(x => x.CariMail == mail);
            if (cari == null)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı" });
            }

            if (profilFoto != null && profilFoto.Length > 0)
            {
                // Dosya uzantısı kontrolü
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(profilFoto.FileName).ToLower();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return Json(new { success = false, message = "Sadece jpg, jpeg, png ve gif formatları desteklenir" });
                }

                // Dosya boyutu kontrolü (5MB)
                if (profilFoto.Length > 5 * 1024 * 1024)
                {
                    return Json(new { success = false, message = "Dosya boyutu 5MB'dan küçük olmalıdır" });
                }

                // Eski fotoğrafı sil
                if (!string.IsNullOrEmpty(cari.ProfilFoto))
                {
                    var eskiFotoPath = Path.Combine(_webHostEnvironment.WebRootPath, cari.ProfilFoto.TrimStart('/'));
                    if (System.IO.File.Exists(eskiFotoPath))
                    {
                        System.IO.File.Delete(eskiFotoPath);
                    }
                }

                // Yeni dosya adı oluştur
                var uniqueFileName = $"profil_{cari.Cariid}_{Guid.NewGuid()}{fileExtension}";
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "profil");
                
                // Klasör yoksa oluştur
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Dosyayı kaydet
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await profilFoto.CopyToAsync(fileStream);
                }

                // Veritabanını güncelle
                cari.ProfilFoto = $"/uploads/profil/{uniqueFileName}";
                c.SaveChanges();

                return Json(new { success = true, message = "Profil fotoğrafı güncellendi", photoUrl = cari.ProfilFoto });
            }

            return Json(new { success = false, message = "Dosya seçilmedi" });
        }

        public ActionResult KargoTakibi()
        {
            var mail = (string)HttpContext.Session.GetString("CariMail");
            if (string.IsNullOrEmpty(mail))
            {
                return RedirectToAction("Index", "Login");
            }

            try
            {
                // Mevcut kullanıcının (Cari) bilgilerini al
                var cari = c.Carilers.Where(x => x.CariMail == mail).FirstOrDefault();
                
                if (cari != null)
                {
                    // 1. Yöntem: SatisId üzerinden eşleşen kargolar (Yeni sistem)
                    // Cari'nin satış ID'lerini liste olarak alalım
                    var satisIds = c.SatisHarekets.Where(s => s.Cariid == cari.Cariid).Select(s => s.Satisid).ToList();

                    // 2. Yöntem: Alici isminde cari adı geçenler (Yedek)
                    string cariAdSoyad = cari.CariAd + " " + cari.CariSoyad;

                    // Filtreleme: Satış ID'si listede olanlar VEYA Alıcı adı eşleşenler
                    var kargolar = c.KargoDetays
                        .Where(x => (x.SatisId != null && satisIds.Contains(x.SatisId.Value)) 
                                    || (x.Alici == cariAdSoyad) 
                                    || (x.Alici == mail) 
                                    || (x.Alici.Contains(mail)))
                        .OrderByDescending(x => x.Tarih)
                        .ToList();

                    ViewBag.CariMail = mail;
                    return View(kargolar);
                }
                
                return View(new List<KargoDetay>());
            }
            catch (Exception ex)
            {
                TempData["Hata"] = "Kargo bilgileri yüklenirken bir hata oluştu: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult KargoSorgula()
        {
            return View();
        }

        [HttpPost]
        public ActionResult KargoSorgula(string takipKodu)
        {
            if (string.IsNullOrEmpty(takipKodu))
            {
                ViewBag.Hata = "Lütfen takip kodu giriniz!";
                return View();
            }

            var kargo = c.KargoDetays.FirstOrDefault(x => x.TakipKodu == takipKodu.Trim());

            if (kargo == null)
            {
                ViewBag.Hata = "Girilen takip koduna ait kargo bulunamadı!";
                return View();
            }

            var takipBilgileri = c.KargoTakips
                .Where(x => x.TakipKodu == takipKodu.Trim())
                .OrderBy(x => x.TarihZaman)
                .ToList();

            ViewBag.KargoDetay = kargo;
            return View("KargoDetay", takipBilgileri);
        }

        [Authorize]
        [HttpGet]
        public ActionResult Urunler(string p)
        {
            var s = c.Uruns.Where(x => x.Durum == true);
            if (!string.IsNullOrEmpty(p))
            {
                s = s.Where(y => y.UrunAd.Contains(p));
            }
            return View(s.ToList());
        }

        [Authorize]
        [HttpGet]
        public ActionResult SatinAl(int id)
        {
            var urun = c.Uruns.Find(id);
            if (urun == null) return NotFound();
            return View(urun);
        }

        [Authorize]
        [HttpPost]
        public ActionResult SatinAl(int Urunid, int Adet)
        {
            var urun = c.Uruns.Find(Urunid);
            var mail = (string)HttpContext.Session.GetString("CariMail");
            var cari = c.Carilers.Where(x => x.CariMail == mail).FirstOrDefault();

            if (urun != null && cari != null)
            {
                if (Adet < 1)
                {
                    ViewBag.Hata = "En az 1 adet seçmelisiniz!";
                    return View(urun);
                }

                if (urun.Stok < Adet)
                {
                    ViewBag.Hata = "Stok yetersiz! Mevcut stok: " + urun.Stok;
                    return View(urun);
                }

                // --- 1. Satış Hareketini Kaydet ---
                SatisHareket satis = new SatisHareket();
                satis.Tarih = DateTime.Parse(DateTime.Now.ToShortDateString());
                satis.Adet = Adet;
                satis.Fiyat = urun.SatisFiyat;
                satis.ToplamTutar = urun.SatisFiyat * Adet;
                satis.Cariid = cari.Cariid;
                satis.Urunid = urun.Urunid;

                // Personel ataması (Varsayılan veya işlem yapan)
                var personel = c.Personels.FirstOrDefault();
                satis.Personelid = personel != null ? personel.Personelid : 1; 
                string personelAd = personel != null ? (personel.PersonelAd + " " + personel.PersonelSoyad) : "Sistem";

                c.SatisHarekets.Add(satis);

                // --- 2. Stok Düş ---
                urun.Stok = (short)(urun.Stok - Adet);
                
                c.SaveChanges(); // ID oluşması için önce kaydet

                // --- 3. Kargo Kodu Oluştur ve Kaydet ---
                Random rnd = new Random();
                string[] harfler = { "A", "B", "C", "D", "K", "L", "M", "N", "P", "R", "S", "T" };
                int s1 = rnd.Next(100, 1000); 
                int s2 = rnd.Next(10, 99);
                string takipKodu = $"{s1}{harfler[rnd.Next(harfler.Length)]}{s2}{harfler[rnd.Next(harfler.Length)]}{rnd.Next(10,99)}"; // Örn: 852K45L12

                KargoDetay kargo = new KargoDetay();
                kargo.Aciklama = $"Sipariş No: {satis.Satisid} oluşturuldu.";
                kargo.TakipKodu = takipKodu;
                kargo.Personel = personelAd;
                kargo.Alici = cari.CariAd + " " + cari.CariSoyad;
                kargo.Tarih = DateTime.Now;
                kargo.Durum = "Sipariş Alındı";
                kargo.SatisId = satis.Satisid; // İlişkiyi buraya kaydediyoruz
                
                c.KargoDetays.Add(kargo);

                // Kargo Hareketleri Başlangıcı
                KargoTakip hareket = new KargoTakip();
                hareket.TakipKodu = takipKodu;
                hareket.TarihZaman = DateTime.Now;
                hareket.Aciklama = "Siparişiniz alındı, kargo kodu oluşturuldu.";
                c.KargoTakips.Add(hareket);

                c.SaveChanges(); // Kargo bilgilerini kaydet

                TempData["Basari"] = $"Siparişiniz alındı! Kargo Takip Kodunuz: {takipKodu}";
                return RedirectToAction("Siparislerim");
            }
            return NotFound();
        }

        public async Task<ActionResult> CikisYap()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                c?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
