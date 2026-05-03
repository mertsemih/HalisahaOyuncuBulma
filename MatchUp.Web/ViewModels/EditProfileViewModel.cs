using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MatchUp.Web.ViewModels
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Kullanıcı Adı")]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Display(Name = "Mevki")]
        public string? Mevki { get; set; }

        [Display(Name = "Şehir")]
        public string? Sehir { get; set; }

        [Display(Name = "Yeni Profil Resmi (Opsiyonel)")]
        public IFormFile? YeniProfilResmi { get; set; }
    }
}
