using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar
{
    public class SatisHareket
    {
        [Key]
        public int Satisid { get; set; }

        public DateTime Tarih { get; set; }
        public int Adet { get; set; }
        public decimal Fiyat { get; set; }
        public decimal ToplamTutar { get; set; }

        public int Urunid { get; set; }
        public int Cariid { get; set; }
        public int Personelid { get; set; }

        [ForeignKey("Urunid")]
        public virtual Urun Urun { get; set; }

        [ForeignKey("Cariid")]
        public virtual Cariler Cariler { get; set; }

        [ForeignKey("Personelid")]
        public virtual Personel Personel { get; set; }
    }
}
// Bu sınıf, satış hareketlerini temsil eder ve Entity Framework ile veritabanı ile etkileşimde bulunmak için kullanılır.