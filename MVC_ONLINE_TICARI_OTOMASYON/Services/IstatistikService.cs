using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using System.Linq;

namespace MVC_ONLINE_TICARI_OTOMASYON.Services
{
    /// <summary>
    /// İstatistik işlemleri için servis implementasyonu
    /// Context DI ile inject edilir
    /// </summary>
    public class IstatistikService : IIstatistikService
    {
        private readonly Context _context;

        /// <summary>
        /// Constructor Injection ile Context alınır
        /// </summary>
        public IstatistikService(Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Toplam ürün sayısını getirir
        /// </summary>
        public int GetToplamUrun()
        {
            return _context.Uruns.Count();
        }

        /// <summary>
        /// Toplam kategori sayısını getirir
        /// </summary>
        public int GetToplamKategori()
        {
            return _context.Kategoris.Count();
        }

        /// <summary>
        /// Toplam personel sayısını getirir
        /// </summary>
        public int GetToplamPersonel()
        {
            return _context.Personels.Count();
        }

        /// <summary>
        /// Toplam cari (müşteri) sayısını getirir
        /// </summary>
        public int GetToplamCari()
        {
            return _context.Carilers.Count();
        }

        /// <summary>
        /// Toplam satış sayısını getirir
        /// </summary>
        public int GetToplamSatis()
        {
            return _context.SatisHarekets.Count();
        }

        /// <summary>
        /// Dashboard için özet bilgileri getirir
        /// </summary>
        public DashboardSummary GetDashboardSummary()
        {
            return new DashboardSummary
            {
                ToplamUrun = GetToplamUrun(),
                ToplamKategori = GetToplamKategori(),
                ToplamPersonel = GetToplamPersonel(),
                ToplamCari = GetToplamCari(),
                ToplamSatis = GetToplamSatis()
            };
        }
    }
}
