using Microsoft.AspNetCore.Mvc;
using MatchUp.Business.Services;
using MatchUp.Core.Entities;
using MatchUp.Web.ViewModels;

namespace MatchUp.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IKullaniciService _kullaniciService;

        public AuthController(IKullaniciService kullaniciService)
        {
            _kullaniciService = kullaniciService;
        }

        // GET: /Auth/Login
        [HttpGet]
        public IActionResult Login()
        {
            // Zaten giriş yapmışsa ana sayfaya yönlendir
            if (HttpContext.Session.GetInt32("KullaniciId") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var kullanici = await _kullaniciService.LoginAsync(model.KullaniciAdi, model.Sifre);
            if (kullanici == null)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı!");
                ViewBag.HataMesaji = "Kullanıcı adı veya şifre hatalı!";
                return View(model);
            }

            // Session'a kullanıcı bilgilerini kaydet
            HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
            HttpContext.Session.SetString("KullaniciAdi", kullanici.KullaniciAdi);
            HttpContext.Session.SetString("AdSoyad", kullanici.AdSoyad);

            return RedirectToAction("Index", "Home");
        }

        // GET: /Auth/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var kullanici = new Kullanici
            {
                AdSoyad = model.AdSoyad,
                KullaniciAdi = model.KullaniciAdi,
                Sifre = model.Sifre,
                Mevki = model.Mevki,
                Sehir = model.Sehir
            };

            var sonuc = await _kullaniciService.RegisterAsync(kullanici, model.ProfilResmi);
            if (!sonuc)
            {
                ModelState.AddModelError("", "Bu kullanıcı adı zaten kullanılıyor!");
                return View(model);
            }

            TempData["BasariMesaji"] = "Kayıt başarılı! Giriş yapabilirsiniz.";
            return RedirectToAction("Login");
        }

        // GET: /Auth/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // GET: /Auth/Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login");

            var kullanici = await _kullaniciService.GetByIdAsync(kullaniciId.Value);
            if (kullanici == null)
                return RedirectToAction("Login");

            return View(kullanici);
        }

        // GET: /Auth/EditProfile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login");

            var kullanici = await _kullaniciService.GetByIdAsync(kullaniciId.Value);
            if (kullanici == null)
                return RedirectToAction("Login");

            var model = new EditProfileViewModel
            {
                AdSoyad = kullanici.AdSoyad,
                KullaniciAdi = kullanici.KullaniciAdi,
                Mevki = kullanici.Mevki,
                Sehir = kullanici.Sehir
            };

            return View(model);
        }

        // POST: /Auth/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var kullanici = await _kullaniciService.GetByIdAsync(kullaniciId.Value);
            if (kullanici == null)
                return RedirectToAction("Login");

            // Kullanıcı adı değişmişse benzersizliğini kontrol et
            if (kullanici.KullaniciAdi != model.KullaniciAdi)
            {
                var usernameExists = await _kullaniciService.KullaniciAdiVarMi(model.KullaniciAdi);
                if (usernameExists)
                {
                    ModelState.AddModelError("KullaniciAdi", "Bu kullanıcı adı zaten kullanılıyor!");
                    return View(model);
                }
            }

            kullanici.AdSoyad = model.AdSoyad;
            kullanici.KullaniciAdi = model.KullaniciAdi;
            kullanici.Mevki = model.Mevki;
            kullanici.Sehir = model.Sehir;

            await _kullaniciService.UpdateProfileAsync(kullanici, model.YeniProfilResmi);

            // Session'ı güncelle
            HttpContext.Session.SetString("KullaniciAdi", kullanici.KullaniciAdi);
            HttpContext.Session.SetString("AdSoyad", kullanici.AdSoyad);

            TempData["BasariMesaji"] = "Profiliniz başarıyla güncellendi.";
            return RedirectToAction("Profile");
        }
    }
}
