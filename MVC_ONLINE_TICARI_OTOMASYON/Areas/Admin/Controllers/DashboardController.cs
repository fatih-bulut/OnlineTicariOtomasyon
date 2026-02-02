using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using MVC_ONLINE_TICARI_OTOMASYON.Services;
using System.Linq;

namespace MVC_ONLINE_TICARI_OTOMASYON.Areas.Admin.Controllers
{
    /// <summary>
    /// Admin Dashboard Controller
    /// Dependency Injection ile IIstatistikService kullanır
    /// </summary>
    [Area("Admin")]
    [Authorize(Roles = "A")]
    public class DashboardController : Controller
    {
        // Dependency Injection ile inject edilen servis
        private readonly IIstatistikService _istatistikService;

        /// <summary>
        /// Constructor Injection - ASP.NET Core DI Container servisi inject eder
        /// </summary>
        public DashboardController(IIstatistikService istatistikService)
        {
            _istatistikService = istatistikService;
        }

        /// <summary>
        /// Dashboard ana sayfa - İstatistikleri servis üzerinden alır
        /// </summary>
        public IActionResult Index()
        {
            // Servis üzerinden istatistikleri alma (DI kullanımı)
            var summary = _istatistikService.GetDashboardSummary();
            
            ViewBag.ToplamUrun = summary.ToplamUrun;
            ViewBag.ToplamKategori = summary.ToplamKategori;
            ViewBag.ToplamPersonel = summary.ToplamPersonel;
            ViewBag.ToplamCari = summary.ToplamCari;

            return View();
        }

        public IActionResult Raporlar()
        {
            return View();
        }

        public IActionResult Ayarlar()
        {
            return View();
        }
    }
}

