# 🚀 MVC Online Ticari Otomasyon

<div align="center">

![.NET Core](https://img.shields.io/badge/.NET%20Core-9.0-512BD4?style=for-the-badge&logo=.net)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET-MVC-512BD4?style=for-the-badge&logo=microsoft)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core-512BD4?style=for-the-badge&logo=nuget)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=for-the-badge&logo=bootstrap)
![AdminLTE](https://img.shields.io/badge/Template-AdminLTE-343a40?style=for-the-badge)

**Modern, Güçlü ve Kapsamlı Ticari Yönetim Çözümü**

[Özellikler](#-özellikler) • [Teknolojiler](#-teknolojiler) • [Kurulum](#-kurulum) • [İletişim](#-i̇letişim)

</div>

---

## 📖 Hakkında

**MVC Online Ticari Otomasyon**, işletmelerin ticari süreçlerini dijitalleştirmek, hızlandırmak ve tek bir merkezden yönetmek için geliştirilmiş profesyonel bir web uygulamasıdır. Stok takibinden faturalandırmaya, personel yönetiminden detaylı grafiksel raporlamalara kadar geniş bir yelpazede çözümler sunar.

Modern web mimarisi (ASP.NET Core MVC & .NET 9.0) ve kullanıcı dostu arayüzü (AdminLTE) ile hem yöneticiler hem de çalışanlar için kesintisiz bir deneyim sağlar.

## ✨ Özellikler

### 🎯 Yönetim Modülleri
*   📦 **Gelişmiş Ürün Yönetimi**: Ürün ekleme, güncelleme, kategori bazlı listeleme ve stok takibi.
*   👥 **Cari (Müşteri) İşlemleri**: Detaylı müşteri profilleri, borç/alacak takibi ve işlem geçmişi.
*   👨‍💼 **Personel ve Departmanlar**: Personel kayıtları, yetkilendirme ve departman bazlı organizasyon.
*   🧾 **Fatura Sistemi**: Dinamik fatura oluşturma, kalem girişi, PDF çıktısı ve arşivleme.
*   🚚 **Kargo Takibi**: Kargo gönderim süreçlerinin izlenmesi ve takibi.
*   📋 **Yapılacaklar Listesi (To-Do)**: İş takibi için entegre not ve görev yönetim sistemi.

### 📊 Raporlama ve Analiz
*   📈 **İnteraktif Grafikler**: Google Charts kullanılarak oluşturulan dinamik pasta, çizgi ve sütun grafikler.
*   📉 **Satış Analizleri**: Dönemsel satış raporları ve ciro analizleri.
*   🧩 **Hızlı Bakış Tabloları**: Kritik verilerin özetlendiği dashboard bileşenleri.

### 🔐 Güvenlik ve Yetkilendirme
*   🔑 **Role-Based Authorization**: Admin ve Personel yetki ayrımları.
*   🛡️ **Güvenli Giriş**: Şifreli kullanıcı doğrulama ve session yönetimi.

## 🛠 Teknolojiler

Bu proje, endüstri standardı modern teknolojiler kullanılarak geliştirilmiştir:

| Alan | Teknoloji |
| :--- | :--- |
| **Backend** | C#, .NET 9.0, ASP.NET Core MVC |
| **Veritabanı** | MS SQL Server, Entity Framework Core (Code First) |
| **Frontend** | HTML5, CSS3, Bootstrap 5, JavaScript, jQuery |
| **UI Framework** | AdminLTE 3.0.4 |
| **Grafikler** | Google Charts, Chart.js |
| **Araçlar** | Visual Studio 2022, Git |

## 🚀 Kurulum

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin:

1.  **Projeyi Klonlayın**
    ```bash
    git clone https://github.com/KULLANICI_ADINIZ/MVC_ONLINE_TICARI_OTOMASYON.git
    ```

2.  **Veritabanı Bağlantısını Yapılandırın**
    `appsettings.json` dosyasındaki `ConnectionStrings` alanını kendi SQL Server bilgilerinize göre düzenleyin.
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=YOUR_SERVER;Database=MvcOnlineTicariDB;Integrated Security=True;..."
    }
    ```

3.  **Migration İşlemlerini Uygulayın**
    Veritabanını oluşturmak için Package Manager Console üzerinden:
    ```resharper
    Update-Database
    ```

4.  **Projeyi Başlatın**
    Visual Studio üzerinden `F5` tuşuna basarak veya terminalden:
    ```bash
    dotnet run
    ```

## 📂 Proje Yapısı

```
MVC_ONLINE_TICARI_OTOMASYON/
├── Controllers/       # İş mantığı ve yönlendirmeler
├── Models/            # Veritabanı tabloları ve sınıflar
├── Views/             # Kullanıcı arayüzü dosyaları (.cshtml)
├── wwwroot/           # Statik dosyalar (CSS, JS, Resimler)
├── Migrations/        # Veritabanı yapılandırma geçmişi
└── appsettings.json   # Proje ayarları
```

## 🤝 İletişim

Sorularınız veya geri bildirimleriniz için iletişime geçmekten çekinmeyin!

<a href="https://linkedin.com/in/fazlifatihbulut" target="_blank">
<img src="https://img.shields.io/badge/linkedin-%230077B5.svg?style=for-the-badge&logo=linkedin&logoColor=white" alt="LinkedIn">
</a>
<a href="mailto:iletisim@example.com">
<img src="https://img.shields.io/badge/email-%23D14836.svg?style=for-the-badge&logo=gmail&logoColor=white" alt="Email">
</a>

---

<div align="center">
⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!
</div>
