using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using System.Collections.Generic;

namespace MVC_ONLINE_TICARI_OTOMASYON.Services
{
    /// <summary>
    /// İstatistik işlemleri için servis arayüzü
    /// Dashboard ve raporlama için kullanılır
    /// </summary>
    public interface IIstatistikService
    {
        /// <summary>
        /// Toplam ürün sayısını getirir
        /// </summary>
        int GetToplamUrun();

        /// <summary>
        /// Toplam kategori sayısını getirir
        /// </summary>
        int GetToplamKategori();

        /// <summary>
        /// Toplam personel sayısını getirir
        /// </summary>
        int GetToplamPersonel();

        /// <summary>
        /// Toplam cari (müşteri) sayısını getirir
        /// </summary>
        int GetToplamCari();

        /// <summary>
        /// Toplam satış sayısını getirir
        /// </summary>
        int GetToplamSatis();

        /// <summary>
        /// Dashboard için özet bilgileri getirir
        /// </summary>
        DashboardSummary GetDashboardSummary();
    }

    /// <summary>
    /// Dashboard özet bilgileri için model sınıfı
    /// </summary>
    public class DashboardSummary
    {
        public int ToplamUrun { get; set; }
        public int ToplamKategori { get; set; }
        public int ToplamPersonel { get; set; }
        public int ToplamCari { get; set; }
        public int ToplamSatis { get; set; }
    }
}
