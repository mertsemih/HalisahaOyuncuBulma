using Microsoft.EntityFrameworkCore;
using MatchUp.Core.Entities;

namespace MatchUp.DataAccess.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Ilan> Ilanlar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Kullanici tablosu konfigürasyonu
            modelBuilder.Entity<Kullanici>(entity =>
            {
                entity.ToTable("Kullanicilar");
                entity.HasIndex(k => k.KullaniciAdi).IsUnique();
                entity.Property(k => k.ProfilResmi).HasColumnType("LONGBLOB");
            });

            // Ilan tablosu konfigürasyonu
            modelBuilder.Entity<Ilan>(entity =>
            {
                entity.ToTable("Ilanlar");
                entity.HasOne(i => i.Kullanici)
                      .WithMany(k => k.Ilanlar)
                      .HasForeignKey(i => i.KullaniciId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed data: varsayılan admin kullanıcısı
            modelBuilder.Entity<Kullanici>().HasData(new Kullanici
            {
                Id = 1,
                AdSoyad = "Admin Kullanıcı",
                KullaniciAdi = "admin",
                Sifre = "admin123", // Gerçek projede hash'lenmelidir
                Mevki = "Forvet",
                Sehir = "İstanbul",
                KayitTarihi = new DateTime(2024, 1, 1)
            });
        }
    }
}
