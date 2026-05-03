using MatchUp.Core.Entities;
using MatchUp.DataAccess.Repositories;
using Microsoft.AspNetCore.Http;

namespace MatchUp.Business.Services
{
    public class KullaniciService : IKullaniciService
    {
        private readonly IKullaniciRepository _kullaniciRepository;

        public KullaniciService(IKullaniciRepository kullaniciRepository)
        {
            _kullaniciRepository = kullaniciRepository;
        }

        public async Task<Kullanici?> LoginAsync(string kullaniciAdi, string sifre)
        {
            var kullanici = await _kullaniciRepository.GetByKullaniciAdiAsync(kullaniciAdi);
            if (kullanici == null || kullanici.Sifre != sifre)
            {
                return null; // Hatalı giriş
            }
            return kullanici;
        }

        public async Task<bool> RegisterAsync(Kullanici kullanici, IFormFile? profilResmi)
        {
            // Kullanıcı adı daha önce alınmış mı kontrolü
            var mevcut = await _kullaniciRepository.GetByKullaniciAdiAsync(kullanici.KullaniciAdi);
            if (mevcut != null)
            {
                return false;
            }

            // Profil resmi BLOB olarak işleniyor
            if (profilResmi != null && profilResmi.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await profilResmi.CopyToAsync(memoryStream);
                kullanici.ProfilResmi = memoryStream.ToArray();
                kullanici.ResimTipi = profilResmi.ContentType;
            }

            kullanici.KayitTarihi = DateTime.Now;
            await _kullaniciRepository.AddAsync(kullanici);
            return true;
        }

        public async Task<Kullanici?> GetByIdAsync(int id)
        {
            return await _kullaniciRepository.GetByIdAsync(id);
        }

        public async Task UpdateProfileAsync(Kullanici kullanici, IFormFile? profilResmi)
        {
            if (profilResmi != null && profilResmi.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await profilResmi.CopyToAsync(memoryStream);
                kullanici.ProfilResmi = memoryStream.ToArray();
                kullanici.ResimTipi = profilResmi.ContentType;
            }

            await _kullaniciRepository.UpdateAsync(kullanici);
        }

        public async Task<bool> KullaniciAdiVarMi(string kullaniciAdi)
        {
            var kullanici = await _kullaniciRepository.GetByKullaniciAdiAsync(kullaniciAdi);
            return kullanici != null;
        }
    }
}
