using MatchUp.Core.Entities;
using Microsoft.AspNetCore.Http;

namespace MatchUp.Business.Services
{
    public interface IKullaniciService
    {
        Task<Kullanici?> LoginAsync(string kullaniciAdi, string sifre);
        Task<bool> RegisterAsync(Kullanici kullanici, IFormFile? profilResmi);
        Task<Kullanici?> GetByIdAsync(int id);
        Task UpdateProfileAsync(Kullanici kullanici, IFormFile? profilResmi);
        Task<bool> KullaniciAdiVarMi(string kullaniciAdi);
    }
}
