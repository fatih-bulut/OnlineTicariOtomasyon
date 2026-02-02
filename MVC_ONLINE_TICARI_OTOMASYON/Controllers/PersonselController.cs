#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.EntityFrameworkCore;
using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using System.IO;
using System.Drawing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace MVC_ONLINE_TICARI_OTOMASYON.Controllers
{
    [Authorize]
    public class PersonselController : Controller

    {

        Context c = new Context();
        private readonly IWebHostEnvironment _environment;

        public PersonselController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }
        
        public ActionResult Index()
        {
            var degerler = c.Personels.Include(x => x.Departman).ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult PersonelEkle()
        {
            List<SelectListItem> deger1 = (from x in c.Departmans.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.DepartmanAd,
                                               Value = x.Departmanid.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;

            return View();
        }

        [HttpPost]
        public ActionResult PersonelEkle(Personel p, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                string dosyaadi = Path.GetFileNameWithoutExtension(file.FileName);
                string uzanti = Path.GetExtension(file.FileName);
                // Unique dosya adı oluşturma
                string fileName = dosyaadi + "_" + Guid.NewGuid().ToString().Substring(0, 5) + uzanti;
                string wwwRootPath = _environment.WebRootPath;
                string path = Path.Combine(wwwRootPath, "Image", fileName);
                
                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                
                p.PersonelGorsel = "/Image/" + fileName;
            }
            else
            {
                // Varsayılan resim veya null kalabilir
                // p.PersonelGorsel = "/Image/default-user.png"; 
            }

            c.Personels.Add(p);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult PersonelGetir (int id)
        {

            List<SelectListItem> deger1 = (from x in c.Departmans.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.DepartmanAd,
                                               Value = x.Departmanid.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;

            var prs = c.Personels.Find(id);
            return View("PersonelGetir",prs);
        }

        public ActionResult PersonelGuncelle(Personel p, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                string dosyaadi = Path.GetFileNameWithoutExtension(file.FileName);
                string uzanti = Path.GetExtension(file.FileName);
                // Unique dosya adı oluşturma
                string fileName = dosyaadi + "_" + Guid.NewGuid().ToString().Substring(0, 5) + uzanti;
                string wwwRootPath = _environment.WebRootPath;
                string path = Path.Combine(wwwRootPath, "Image", fileName);
                
                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                
                p.PersonelGorsel = "/Image/" + fileName;
            }

            var prs = c.Personels.Find(p.Personelid);
            prs.PersonelAd = p.PersonelAd;
            prs.PersonelSoyad = p.PersonelSoyad;
            prs.Departmanid = p.Departmanid;
            
            // Eğer yeni görsel yüklendiyse onu kaydet, yoksa eskisi kalsın
            if (!string.IsNullOrEmpty(p.PersonelGorsel))
            {
                prs.PersonelGorsel = p.PersonelGorsel;
            }
            
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Liste sayfasına yönlendir
        }

        public ActionResult PersonelListe()
        {
            var sorgu = c.Personels.Include(x => x.Departman).ToList();
            return View(sorgu);
        }
    }
}
