using MatchUp.Core.Entities;
using MatchUp.DataAccess.Repositories;

namespace MatchUp.Business.Services
{
    public class IlanService : IIlanService
    {
        private readonly IIlanRepository _ilanRepository;

        public IlanService(IIlanRepository ilanRepository)
        {
            _ilanRepository = ilanRepository;
        }

        public async Task<List<Ilan>> GetAllActiveAsync()
        {
            return await _ilanRepository.GetAllActiveAsync();
        }

        public async Task<List<Ilan>> GetAllPastAsync()
        {
            return await _ilanRepository.GetAllPastAsync();
        }

        public async Task<Ilan?> GetByIdAsync(int id)
        {
            return await _ilanRepository.GetByIdAsync(id);
        }

        public async Task<List<Ilan>> SearchAsync(string? sehir, string? ilce, string? mevki, string? ilanTuru)
        {
            return await _ilanRepository.SearchAsync(sehir, ilce, mevki, ilanTuru);
        }

        public async Task<List<Ilan>> GetByKullaniciIdAsync(int kullaniciId)
        {
            return await _ilanRepository.GetByKullaniciIdAsync(kullaniciId);
        }

        public async Task CreateAsync(Ilan ilan)
        {
            ilan.IlanTarihi = DateTime.Now;
            ilan.AktifMi = true;
            await _ilanRepository.AddAsync(ilan);
        }

        public async Task UpdateAsync(Ilan ilan)
        {
            await _ilanRepository.UpdateAsync(ilan);
        }

        public async Task SoftDeleteAsync(int id)
        {
            await _ilanRepository.SoftDeleteAsync(id);
        }
    }
}
