/* using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MVC_ONLINE_TICARI_OTOMASYON.Migrations
{
    /// <summary>
    /// Örnek Migration - Code First CreateTable Yapısı Gösterimi
    /// NOT: Bu migration sadece örnek amaçlıdır, veritabanına uygulanmaz.
    /// </summary>
    public partial class ExampleCreateTable : Migration
    {
        /// <summary>
        /// Up metodu - Veritabanına yeni tablolar ekler
        /// </summary>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // KargoDetays tablosu oluşturma
            migrationBuilder.CreateTable(
                name: "dbo.KargoDetays",
                columns: table => new
                {
                    KargoDetayid = table.Column<int>(nullable: false, : true),
                    Aciklama = table.Column<string>(maxLength: 300, unicode: false),
                    TakipKodu = table.Column<string>(maxLength: 10, unicode: false),
                    Personel = table.Column<string>(maxLength: 20, unicode: false),
                    Alici = table.Column<string>(maxLength: 20, unicode: false),
                    Tarih = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KargoDetays", x => x.KargoDetayid);
                });

            // KargoTakips tablosu oluşturma
            migrationBuilder.CreateTable(
                name: "dbo.KargoTakips",
                columns: table => new
                {
                    KargoTakipid = table.Column<int>(nullable: false, identity: true),
                    TakipKodu = table.Column<string>(maxLength: 10, unicode: false),
                    Aciklama = table.Column<string>(maxLength: 100, unicode: false),
                    TarihZaman = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KargoTakips", x => x.KargoTakipid);
                });

            // Kategoris tablosu oluşturma
            migrationBuilder.CreateTable(
                name: "dbo.Kategoris",
                columns: table => new
                {
                    KategoriID = table.Column<int>(nullable: false, identity: true),
                    KategoriAd = table.Column<string>(maxLength: 30, unicode: false, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoris", x => x.KategoriID);
                });

            // Uruns tablosu - ForeignKey ile Kategori ilişkisi
            migrationBuilder.CreateTable(
                name: "dbo.Uruns",
                columns: table => new
                {
                    Urunid = table.Column<int>(nullable: false, identity: true),
                    UrunAd = table.Column<string>(maxLength: 30, unicode: false, nullable: false),
                    Marka = table.Column<string>(maxLength: 30, unicode: false, nullable: false),
                    Stok = table.Column<short>(nullable: false),
                    AlisFiyat = table.Column<decimal>(precision: 18, scale: 2),
                    SatisFiyat = table.Column<decimal>(precision: 18, scale: 2),
                    Durum = table.Column<bool>(nullable: false),
                    Kategoriid = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uruns", x => x.Urunid);
                    table.ForeignKey(
                        name: "FK_Uruns_Kategoris",
                        column: x => x.Kategoriid,
                        principalTable: "dbo.Kategoris",
                        principalColumn: "KategoriID",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <summary>
        /// Down metodu - Tabloları geri alır (siler)
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable("dbo.Uruns");
            migrationBuilder.DropTable("dbo.Kategoris");
            migrationBuilder.DropTable("dbo.KargoTakips");
            migrationBuilder.DropTable("dbo.KargoDetays");
        }
    }
}
*/