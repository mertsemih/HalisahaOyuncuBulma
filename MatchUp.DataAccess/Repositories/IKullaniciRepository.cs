using MatchUp.Core.Entities;

namespace MatchUp.DataAccess.Repositories
{
    public interface IKullaniciRepository
    {
        Task<Kullanici?> GetByIdAsync(int id);
        Task<Kullanici?> GetByKullaniciAdiAsync(string kullaniciAdi);
        Task<List<Kullanici>> GetAllAsync();
        Task AddAsync(Kullanici kullanici);
        Task UpdateAsync(Kullanici kullanici);
        Task DeleteAsync(int id);
    }
}
