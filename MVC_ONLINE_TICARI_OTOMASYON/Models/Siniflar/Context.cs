using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar
{
    /// <summary>
    /// Entity Framework Core 9.0 DbContext sınıfı
    /// Veritabanı bağlantısı ve entity konfigürasyonları burada yapılır
    /// </summary>
    public class Context : DbContext
    {
        /// <summary>
        /// Parametresiz constructor - DI için gerekli
        /// </summary>
        public Context()
        {
        }

        /// <summary>
        /// DbContextOptions ile constructor - DI ve test için kullanılır
        /// </summary>
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        /// <summary>
        /// Veritabanı bağlantısı yapılandırması
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // appsettings.json'dan da okunabilir, şimdilik hardcoded
                optionsBuilder.UseSqlServer(
                    "Server=MUCAHIT\\SQLEXPRESS;Database=mvcdb;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True");
            }
        }

        /// <summary>
        /// Model oluşturma - İlişkiler ve konfigürasyonlar
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Decimal Precision Settings
            modelBuilder.Entity<FaturaKalem>().Property(x => x.BiriFiyat).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<FaturaKalem>().Property(x => x.Tutar).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Faturalar>().Property(x => x.Toplam).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Gider>().Property(x => x.Tutar).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<SatisHareket>().Property(x => x.Fiyat).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<SatisHareket>().Property(x => x.ToplamTutar).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Urun>().Property(x => x.AlisFiyat).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Urun>().Property(x => x.SatisFiyat).HasColumnType("decimal(18,2)");

            // Table Mapping Fixes
            // Veritabanı tablo adı 'Departmen' olarak belirtildi.
            modelBuilder.Entity<Departman>().ToTable("Departmen");

            base.OnModelCreating(modelBuilder);
        }


        public DbSet<Admin> Admins { get; set; }
        public DbSet<Cariler> Carilers { get; set; }
        public DbSet<FaturaKalem> FaturaKalems { get; set; }
        public DbSet<Faturalar> Faturalars { get; set; }
        public DbSet<Departman> Departmans { get; set; }
        public DbSet<Kategori> Kategoris { get; set; }
        public DbSet<Personel> Personels { get; set; }
        public DbSet<Gider> Giders { get; set; }
        public DbSet<SatisHareket> SatisHarekets { get; set; }
        public DbSet<Urun> Uruns { get; set; }

        public DbSet<Mesajlar> mesajlars { get; set; }

        public DbSet<Detay> Detays { get; set; }

        public DbSet<KargoDetay> KargoDetays { get; set; }

        public DbSet<KargoTakip> KargoTakips { get; set; }

        public DbSet<Yapilacak> Yapilacaks { get; set; }

    }
}