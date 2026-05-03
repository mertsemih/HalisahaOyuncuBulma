using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatchUp.Core.Entities
{
    public class Ilan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int KullaniciId { get; set; }

        [Required(ErrorMessage = "İlan türü seçilmelidir.")]
        [StringLength(50)]
        [Display(Name = "İlan Türü")]
        public string IlanTuru { get; set; } = string.Empty; // "Oyuncu Aranıyor" veya "Takım Aranıyor"

        [Required(ErrorMessage = "Başlık alanı zorunludur.")]
        [StringLength(200)]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Required(ErrorMessage = "Şehir alanı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Şehir")]
        public string Sehir { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "İlçe")]
        public string? Ilce { get; set; }

        [StringLength(50)]
        [Display(Name = "Aranan Mevki")]
        public string? ArananMevki { get; set; }

        [Display(Name = "Maç Tarihi")]
        public DateTime? MacTarihi { get; set; }

        [Display(Name = "İlan Tarihi")]
        public DateTime IlanTarihi { get; set; } = DateTime.Now;

        [Display(Name = "Aktif Mi?")]
        public bool AktifMi { get; set; } = true;

        // Navigation property
        [ForeignKey("KullaniciId")]
        public virtual Kullanici? Kullanici { get; set; }
    }
}
