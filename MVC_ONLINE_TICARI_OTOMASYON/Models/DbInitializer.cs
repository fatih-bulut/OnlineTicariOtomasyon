using System;
using System.Collections.Generic;
using System.Linq;
using MVC_ONLINE_TICARI_OTOMASYON.Models.Siniflar;

namespace MVC_ONLINE_TICARI_OTOMASYON.Models
{
    public static class DbInitializer
    {
        public static void Seed(Context context)
        {
            context.Database.EnsureCreated();

            if (!context.Kategoris.Any())
            {
                var kategoriler = new List<Kategori>
                {
                    new Kategori { KategoriAd = "Bilgisayar" },
                    new Kategori { KategoriAd = "Beyaz Eşya" },
                    new Kategori { KategoriAd = "Küçük Ev Aletleri" },
                    new Kategori { KategoriAd = "Giyim" },
                    new Kategori { KategoriAd = "Mobilya" },
                    new Kategori { KategoriAd = "Kırtasiye" },
                    new Kategori { KategoriAd = "Kozmetik" },
                    new Kategori { KategoriAd = "Elektronik" },
                    new Kategori { KategoriAd = "Spor & Outdoor" },
                    new Kategori { KategoriAd = "Kitap & Müzik" }
                };
                context.Kategoris.AddRange(kategoriler);
                context.SaveChanges();
            }

            // 2. Departmanlar
            if (!context.Departmans.Any())
            {
                var departmanlar = new List<Departman>
                {
                    new Departman { DepartmanAd = "Satış Departmanı", Durum = true },
                    new Departman { DepartmanAd = "Muhasebe", Durum = true },
                    new Departman { DepartmanAd = "İnsan Kaynakları", Durum = true },
                    new Departman { DepartmanAd = "Teknik Servis", Durum = true },
                    new Departman { DepartmanAd = "Lojistik", Durum = true },
                    new Departman { DepartmanAd = "Pazarlama", Durum = true },
                    new Departman { DepartmanAd = "Yönetim", Durum = true }
                };
                context.Departmans.AddRange(departmanlar);
                context.SaveChanges();
            }

            // 3. Cariler (Müşteriler)
            if (!context.Carilers.Any())
            {
                var sehirler = new[] { "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya", "Adana", "Konya", "Gaziantep", "Şanlıurfa", "Kocaeli" };
                var isimler = new[] { "Ali", "Ayşe", "Mehmet", "Zeynep", "Ahmet", "Fatma", "Mustafa", "Elif", "Emre", "Selin", "Burak", "Gamze", "Can", "Esra", "Oğuz", "Merve" };
                var soyisimler = new[] { "Yılmaz", "Kaya", "Demir", "Çelik", "Şahin", "Yıldız", "Özdemir", "Arslan", "Doğan", "Kılıç", "Aslan", "Çetin", "Kara", "Koç" };

                var cariler = new List<Cariler>();
                var rnd = new Random();

                for (int i = 0; i < 50; i++)
                {
                    string ad = isimler[rnd.Next(isimler.Length)];
                    string soyad = soyisimler[rnd.Next(soyisimler.Length)];
                    string sehir = sehirler[rnd.Next(sehirler.Length)];

                    cariler.Add(new Cariler
                    {
                        CariAd = ad,
                        CariSoyad = soyad,
                        CariSehir = sehir,
                        CariMail = $"{ad.ToLower()}.{soyad.ToLower()}{i}@testmail.com",
                        CariSifre = "123456", // Şifreleme yoksa düz metin
                        Durum = true,
                        ProfilFoto = $"https://ui-avatars.com/api/?name={ad}+{soyad}&background=random"
                    });
                }
                context.Carilers.AddRange(cariler);
                context.SaveChanges();
            }

            // 4. Personeller
            if (!context.Personels.Any())
            {
                var isimler = new[] { "Deniz", "Cem", "Ece", "Hakan", "Gizem", "Onur", "Pelin", "Serkan", "Buse", "Kaan" };
                var departmanIds = context.Departmans.Select(d => d.Departmanid).ToList();
                var rnd = new Random();

                var personeller = new List<Personel>();
                for (int i = 0; i < 20; i++)
                {
                    string ad = isimler[rnd.Next(isimler.Length)];
                    personeller.Add(new Personel
                    {
                        PersonelAd = ad,
                        PersonelSoyad = "Personel",
                        Departmanid = departmanIds[rnd.Next(departmanIds.Count)],
                        PersonelGorsel = $"https://ui-avatars.com/api/?name={ad}+Personel&background=0D8ABC&color=fff"
                    });
                }
                context.Personels.AddRange(personeller);
                context.SaveChanges();
            }

            // 5. Ürünler
            if (!context.Uruns.Any())
            {
                var kategoriIds = context.Kategoris.Select(k => k.KategoriID).ToList();
                var rnd = new Random();
                var urunler = new List<Urun>();

                string[] urunAdlari = { "Laptop", "Buzdolabı", "Çamaşır Makinesi", "Bulaşık Makinesi", "Ütü", "Fırın", "Mikrodalga", "Robot Süpürge", "Televizyon", "Klavye", "Mouse", "Kulaklık", "Yazıcı", "Tişört", "Pantolon", "Gömlek", "Ceket", "Mont", "Ayakkabı", "Çanta", "Saat", "Parfüm", "Ruj", "Krem", "Şampuan", "Masa", "Sandalye", "Kitaplık", "Koltuk", "Yatak" };
                string[] markalar = { "Samsung", "LG", "Bosch", "Arçelik", "Beko", "Vestel", "Apple", "Asus", "Lenovo", "HP", "Dell", "Nike", "Adidas", "Puma", "Zara", "H&M", "Koton", "Mavi", "L'Oreal", "Nivea", "IKEA", "Kelebek" };

                for (int i = 0; i < 100; i++)
                {
                    decimal alis = rnd.Next(100, 10000);
                    int katIndex = rnd.Next(kategoriIds.Count);
                    int kategoriId = kategoriIds[katIndex];
                    
                    // Görsel için kategoriye göre basit bir mantık veya rastgele
                    string imageCategory = "technology"; // Default
                    // Basit kategori eşleştirme (id'ye göre değil sıraya göre tahmin)
                    if (kategoriId == kategoriIds[0]) imageCategory = "computer";
                    if (kategoriId == kategoriIds[1]) imageCategory = "appliances";
                    if (kategoriId == kategoriIds[3]) imageCategory = "clothing";
                    if (kategoriId == kategoriIds[4]) imageCategory = "furniture";

                    urunler.Add(new Urun
                    {
                        UrunAd = urunAdlari[rnd.Next(urunAdlari.Length)] + " " + (char)('A' + rnd.Next(0, 26)) + rnd.Next(100, 999),
                        Marka = markalar[rnd.Next(markalar.Length)],
                        Stok = (short)rnd.Next(10, 500),
                        AlisFiyat = alis,
                        SatisFiyat = alis * (1.1m + (decimal)rnd.NextDouble() * 0.5m), // %10 - %60 arası kâr
                        Durum = true,
                        // Picsum photos: her seferinde farklı resim için random query param
                        UrunGorsel = $"https://picsum.photos/seed/{i}/300/400", 
                        Kategoriid = kategoriId
                    });
                }
                context.Uruns.AddRange(urunler);
                context.SaveChanges();
            }

            // 6. Satış Hareketleri
            if (!context.SatisHarekets.Any())
            {
                var cariler = context.Carilers.ToList();
                var personeller = context.Personels.ToList();
                var urunler = context.Uruns.ToList();
                var rnd = new Random();
                var satislar = new List<SatisHareket>();

                // 200 adet rastgele satış
                for (int i = 0; i < 200; i++)
                {
                    var urun = urunler[rnd.Next(urunler.Count)];
                    int adet = rnd.Next(1, 10);
                    decimal fiyat = urun.SatisFiyat; // Satış anındaki fiyat

                    satislar.Add(new SatisHareket
                    {
                        Tarih = DateTime.Now.AddDays(-rnd.Next(1, 365)), // Son bir yıl
                        Adet = adet,
                        Fiyat = fiyat,
                        ToplamTutar = adet * fiyat,
                        Urunid = urun.Urunid,
                        Cariid = cariler[rnd.Next(cariler.Count)].Cariid,
                        Personelid = personeller[rnd.Next(personeller.Count)].Personelid
                    });
                }
                context.SatisHarekets.AddRange(satislar);
                context.SaveChanges();
            }

             // 7. Faturalar ve Kalemleri
            if (!context.Faturalars.Any())
            {
                var faturalar = new List<Faturalar>();
                var rnd = new Random();
                for (int i = 0; i < 50; i++)
                {
                    var fatura = new Faturalar
                    {
                        FaturaSeriNo = ((char)('A' + rnd.Next(0, 26))).ToString(),
                        FaturaSiraNo = (10000 + i).ToString(),
                        Tarih = DateTime.Now.AddDays(-rnd.Next(1, 180)),
                        Saat = $"{rnd.Next(8, 18):00}:{rnd.Next(0, 59):00}",
                        VergiDairesi = "Merkez VD",
                        TeslimEden = "Muhasebe",
                        TeslimAlan = "Müşteri",
                        Toplam = 0 // Kalemlerden hesaplanacak
                    };

                    // Fatura kalemleri
                    var kalemler = new List<FaturaKalem>();
                    int kalemSayisi = rnd.Next(1, 6);
                    decimal toplamTutar = 0;

                    for (int k = 0; k < kalemSayisi; k++)
                    {
                        decimal birimFiyat = rnd.Next(50, 2000);
                        int miktar = rnd.Next(1, 10);
                        decimal tutar = birimFiyat * miktar;
                        toplamTutar += tutar;

                        kalemler.Add(new FaturaKalem
                        {
                            Aciklama = $"Ürün Kalemi {k+1}",
                            Miktar = miktar,
                            BiriFiyat = birimFiyat,
                            Tutar = tutar,
                            Faturalar = fatura // İlişki
                        });
                    }

                    fatura.Toplam = toplamTutar;
                    fatura.FaturaKalems = kalemler;
                    faturalar.Add(fatura);
                }
                context.Faturalars.AddRange(faturalar);
                context.SaveChanges();
            }
        }
    }
}
