using System.ComponentModel.DataAnnotations;

namespace MatchUp.Web.ViewModels
{
    public class IlanCreateViewModel
    {
        [Required(ErrorMessage = "İlan türü seçilmelidir.")]
        [Display(Name = "İlan Türü")]
        public string IlanTuru { get; set; } = string.Empty;

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(200)]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Required(ErrorMessage = "Şehir zorunludur.")]
        [Display(Name = "Şehir")]
        public string Sehir { get; set; } = string.Empty;

        [Display(Name = "İlçe")]
        public string? Ilce { get; set; }

        [Display(Name = "Aranan Mevki")]
        public string? ArananMevki { get; set; }

        [Display(Name = "Maç Tarihi")]
        [DataType(DataType.DateTime)]
        public DateTime? MacTarihi { get; set; }
    }
}
