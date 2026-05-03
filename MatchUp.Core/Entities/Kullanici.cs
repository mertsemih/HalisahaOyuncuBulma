using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatchUp.Core.Entities
{
    public class Kullanici
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Kullanıcı Adı")]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre alanı zorunludur.")]
        [StringLength(255)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Mevki")]
        public string? Mevki { get; set; }

        [StringLength(50)]
        [Display(Name = "Şehir")]
        public string? Sehir { get; set; }

        // Profil resmi BLOB olarak veritabanında saklanır
        [Column(TypeName = "LONGBLOB")]
        [Display(Name = "Profil Resmi")]
        public byte[]? ProfilResmi { get; set; }

        [StringLength(100)]
        public string? ResimTipi { get; set; } // Örn: image/jpeg, image/png

        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Ilan>? Ilanlar { get; set; }
    }
}
