using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_ONLINE_TICARI_OTOMASYON.Migrations
{
    /// <inheritdoc />
    public partial class FixRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Veritabanı şeması zaten beklenen yapıda olduğu için (EF6'dan kalma),
            // EF Core'un drop/create işlemlerini atlıyoruz.
            // Bu migration sadece model ile veritabanı arasındaki senkronizasyon kaydını oluşturacak.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Boş migration.
        }
    }
}
