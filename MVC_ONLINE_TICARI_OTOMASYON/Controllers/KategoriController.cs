using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using MVC_ONLINE_TICARI_OTOMASYON.Services;
using X.PagedList;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MVC_ONLINE_TICARI_OTOMASYON.Controllers
{
  
    [Authorize]
    public class KategoriController : Controller
    {
        // Dependency Injection ile inject edilen servis
        private readonly IKategoriService _kategoriService;
        private readonly Context _context;

      
        public KategoriController(IKategoriService kategoriService, Context context)
        {
            _kategoriService = kategoriService;
            _context = context;
        }

        public ActionResult Index(int sayfa = 1)
        {
           
            var degerler = _kategoriService.GetAll().ToPagedList(sayfa, 5);
            return View(degerler);
        }

        [HttpGet]
        public ActionResult KategoriEkle()
        {
            return View();
        }

        /// <summary>
        /// Yeni kategori ekleme - Servis kullanarak
        /// </summary>
        [HttpPost]
        public ActionResult KategoriEkle(Kategori k)
        {
            if (ModelState.IsValid)
            {
                _kategoriService.Add(k);
                TempData["SuccessMessage"] = "Kategori başarıyla eklendi!";
                return RedirectToAction("Index");
            }
            return View(k);
        }

        /// <summary>
        /// Kategori silme - Servis kullanarak
        /// </summary>
        public ActionResult KategoriSil(int id)
        {
            // Kategoride aktif ürün var mı kontrol et
            var urunVarMi = _context.Uruns.Any(x => x.Kategoriid == id && x.Durum == true);
            if (urunVarMi)
            {
                TempData["ErrorMessage"] = "Bu kategoriye ait ürünler bulunduğu için silinemez! Önce ürünleri siliniz veya pasife alınız.";
                return RedirectToAction("Index");
            }

            _kategoriService.Delete(id);
            TempData["SuccessMessage"] = "Kategori başarıyla silindi!";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Kategori düzenleme için getirme
        /// </summary>
        public ActionResult KategoriGetir(int id)
        {
            var kategori = _kategoriService.GetById(id);
            return View("KategoriGetir", kategori);
        }

        /// <summary>
        /// Kategori güncelleme - Servis kullanarak
        /// </summary>
        public ActionResult KategoriGuncelle(Kategori k)
        {
            if (ModelState.IsValid)
            {
                _kategoriService.Update(k);
                TempData["SuccessMessage"] = "Kategori başarıyla güncellendi!";
                return RedirectToAction("Index");
            }
            return View("KategoriGetir", k);
        }

        /// <summary>
        /// Deneme sayfası - Context doğrudan kullanım örneği (hibrit yaklaşım)
        /// </summary>
        public ActionResult Deneme()
        {
            Class3 cs = new Class3();
            cs.Kategoriler = new SelectList(_context.Kategoris, "KategoriID", "KategoriAd");
            cs.Urunler = new SelectList(_context.Uruns, "UrunID", "UrunAd");
            return View(cs);
        }
    }
}
