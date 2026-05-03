using Microsoft.AspNetCore.Mvc;
using MatchUp.Business.Services;

namespace MatchUp.Web.Controllers
{
    public class ImageController : Controller
    {
        private readonly IKullaniciService _kullaniciService;

        public ImageController(IKullaniciService kullaniciService)
        {
            _kullaniciService = kullaniciService;
        }

        // GET: /Image/GetProfileImage/5
        // Veritabanındaki BLOB resmi FileResult olarak döndürür
        public async Task<IActionResult> GetProfileImage(int id)
        {
            var kullanici = await _kullaniciService.GetByIdAsync(id);

            if (kullanici?.ProfilResmi != null && kullanici.ProfilResmi.Length > 0)
            {
                return File(kullanici.ProfilResmi, kullanici.ResimTipi ?? "image/jpeg");
            }

            // Varsayılan profil resmi yoksa placeholder döndür
            return Redirect("/images/default-avatar.png");
        }
    }
}
