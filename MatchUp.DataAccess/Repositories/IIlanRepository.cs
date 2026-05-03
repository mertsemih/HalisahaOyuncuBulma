using MatchUp.Core.Entities;

namespace MatchUp.DataAccess.Repositories
{
    public interface IIlanRepository
    {
        Task<Ilan?> GetByIdAsync(int id);
        Task<List<Ilan>> GetAllActiveAsync();
        Task<List<Ilan>> GetAllPastAsync();
        Task<List<Ilan>> SearchAsync(string? sehir, string? ilce, string? mevki, string? ilanTuru);
        Task<List<Ilan>> GetByKullaniciIdAsync(int kullaniciId);
        Task AddAsync(Ilan ilan);
        Task UpdateAsync(Ilan ilan);
        Task SoftDeleteAsync(int id);
    }
}
