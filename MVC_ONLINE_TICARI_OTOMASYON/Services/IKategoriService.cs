using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using System.Collections.Generic;

namespace MVC_ONLINE_TICARI_OTOMASYON.Services
{
    /// <summary>
    /// Kategori işlemleri için servis arayüzü
    /// Dependency Injection ile kullanılır
    /// </summary>
    public interface IKategoriService
    {
        /// <summary>
        /// Tüm kategorileri getirir
        /// </summary>
        List<Kategori> GetAll();

        /// <summary>
        /// ID'ye göre kategori getirir
        /// </summary>
        Kategori GetById(int id);

        /// <summary>
        /// Yeni kategori ekler
        /// </summary>
        void Add(Kategori kategori);

        /// <summary>
        /// Kategori günceller
        /// </summary>
        void Update(Kategori kategori);

        /// <summary>
        /// Kategori siler
        /// </summary>
        void Delete(int id);

        /// <summary>
        /// Toplam kategori sayısını getirir
        /// </summary>
        int GetCount();
    }
}
