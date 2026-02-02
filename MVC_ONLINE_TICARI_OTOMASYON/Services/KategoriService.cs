using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;
using System.Collections.Generic;
using System.Linq;

namespace MVC_ONLINE_TICARI_OTOMASYON.Services
{
    /// <summary>
    /// Kategori işlemleri için servis implementasyonu
    /// IKategoriService interface'ini implement eder
    /// Context DI ile inject edilir
    /// </summary>
    public class KategoriService : IKategoriService
    {
        private readonly Context _context;

        /// <summary>
        /// Constructor Injection ile Context alınır
        /// </summary>
        public KategoriService(Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Tüm kategorileri getirir
        /// </summary>
        public List<Kategori> GetAll()
        {
            return _context.Kategoris.ToList();
        }

        /// <summary>
        /// ID'ye göre kategori getirir
        /// </summary>
        public Kategori GetById(int id)
        {
            return _context.Kategoris.Find(id);
        }

        /// <summary>
        /// Yeni kategori ekler
        /// </summary>
        public void Add(Kategori kategori)
        {
            _context.Kategoris.Add(kategori);
            _context.SaveChanges();
        }

        /// <summary>
        /// Kategori günceller
        /// </summary>
        public void Update(Kategori kategori)
        {
            var existing = _context.Kategoris.Find(kategori.KategoriID);
            if (existing != null)
            {
                existing.KategoriAd = kategori.KategoriAd;
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Kategori siler
        /// </summary>
        public void Delete(int id)
        {
            var kategori = _context.Kategoris.Find(id);
            if (kategori != null)
            {
                _context.Kategoris.Remove(kategori);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Toplam kategori sayısını getirir
        /// </summary>
        public int GetCount()
        {
            return _context.Kategoris.Count();
        }
    }
}
