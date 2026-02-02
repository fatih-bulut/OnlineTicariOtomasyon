using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar
{
    public class Urun
    {
        [Key]
        public int Urunid { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(30, ErrorMessage = "Ürün adı en fazla 30 karakter olabilir.")]
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [Display(Name = "Ürün Adı")]
        public string UrunAd { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(30, ErrorMessage = "Marka en fazla 30 karakter olabilir.")]
        [Required(ErrorMessage = "Marka zorunludur.")]
        [Display(Name = "Marka")]
        public string Marka { get; set; }

        [Display(Name = "Stok Adedi")]
        [Range(0, 10000, ErrorMessage = "Stok 0 ile 10000 arasında olmalıdır.")]
        public short Stok { get; set; }

        [Display(Name = "Alış Fiyatı")]
        [Range(0.01, 1000000, ErrorMessage = "Alış fiyatı geçerli bir değer olmalıdır.")]
        public decimal AlisFiyat { get; set; }

        [Display(Name = "Satış Fiyatı")]
        [Range(0.01, 1000000, ErrorMessage = "Satış fiyatı geçerli bir değer olmalıdır.")]
        public decimal SatisFiyat { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool Durum { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(250)]
        [Display(Name = "Ürün Görseli")]
        public string UrunGorsel { get; set; }

        [Display(Name = "Kategori")]
        public int Kategoriid { get; set; }

        [ForeignKey("Kategoriid")]
        public virtual Kategori Kategori { get; set; }

        public virtual ICollection<SatisHareket> SatisHarekets { get; set; }
    }
}
