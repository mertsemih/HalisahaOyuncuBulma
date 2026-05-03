namespace MatchUp.Web.ViewModels
{
    public class IlanSearchViewModel
    {
        public string? Sehir { get; set; }
        public string? Ilce { get; set; }
        public string? Mevki { get; set; }
        public string? IlanTuru { get; set; }
        public List<MatchUp.Core.Entities.Ilan> Sonuclar { get; set; } = new();
    }
}
