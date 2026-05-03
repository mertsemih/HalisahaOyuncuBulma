using MatchUp.Core.Entities;

namespace MatchUp.Business.Services
{
    public interface IIlanService
    {
        Task<List<Ilan>> GetAllActiveAsync();
        Task<List<Ilan>> GetAllPastAsync();
        Task<Ilan?> GetByIdAsync(int id);
        Task<List<Ilan>> SearchAsync(string? sehir, string? ilce, string? mevki, string? ilanTuru);
        Task<List<Ilan>> GetByKullaniciIdAsync(int kullaniciId);
        Task CreateAsync(Ilan ilan);
        Task UpdateAsync(Ilan ilan);
        Task SoftDeleteAsync(int id);
    }
}
