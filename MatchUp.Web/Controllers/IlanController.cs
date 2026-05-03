using Microsoft.AspNetCore.Mvc;
using MatchUp.Business.Services;
using MatchUp.Core.Entities;
using MatchUp.Web.ViewModels;

namespace MatchUp.Web.Controllers
{
    public class IlanController : Controller
    {
        private readonly IIlanService _ilanService;

        public IlanController(IIlanService ilanService)
        {
            _ilanService = ilanService;
        }

        // GET: /Ilan - Tüm aktif ilanları listele
        public async Task<IActionResult> Index()
        {
            var ilanlar = await _ilanService.GetAllActiveAsync();
            return View(ilanlar);
        }

        // GET: /Ilan/PastAds - Geçmiş ilanları listele
        public async Task<IActionResult> PastAds()
        {
            var ilanlar = await _ilanService.GetAllPastAsync();
            return View(ilanlar);
        }

        // GET: /Ilan/Search - Arama sayfası
        [HttpGet]
        public async Task<IActionResult> Search(string? sehir, string? ilce, string? mevki, string? ilanTuru)
        {
            var model = new IlanSearchViewModel
            {
                Sehir = sehir,
                Ilce = ilce,
                Mevki = mevki,
                IlanTuru = ilanTuru
            };

            // Eğer herhangi bir filtre varsa arama yap
            if (!string.IsNullOrWhiteSpace(sehir) || !string.IsNullOrWhiteSpace(ilce) ||
                !string.IsNullOrWhiteSpace(mevki) || !string.IsNullOrWhiteSpace(ilanTuru))
            {
                model.Sonuclar = await _ilanService.SearchAsync(sehir, ilce, mevki, ilanTuru);
            }
            else
            {
                model.Sonuclar = await _ilanService.GetAllActiveAsync();
            }

            return View(model);
        }

        // GET: /Ilan/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var ilan = await _ilanService.GetByIdAsync(id);
            if (ilan == null)
            {
                return NotFound();
            }
            return View(ilan);
        }

        // GET: /Ilan/Create
        [HttpGet]
        public IActionResult Create()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
            {
                TempData["HataMesaji"] = "İlan oluşturmak için giriş yapmalısınız!";
                return RedirectToAction("Login", "Auth");
            }
            return View();
        }

        // POST: /Ilan/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IlanCreateViewModel model)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Auth");

            if (model.MacTarihi.HasValue && model.MacTarihi.Value < DateTime.Now)
            {
                ModelState.AddModelError("MacTarihi", "Maç tarihi geçmiş bir tarih olamaz.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ilan = new Ilan
            {
                KullaniciId = kullaniciId.Value,
                IlanTuru = model.IlanTuru,
                Baslik = model.Baslik,
                Aciklama = model.Aciklama,
                Sehir = model.Sehir,
                Ilce = model.Ilce,
                ArananMevki = model.ArananMevki,
                MacTarihi = model.MacTarihi
            };

            await _ilanService.CreateAsync(ilan);
            TempData["BasariMesaji"] = "İlan başarıyla oluşturuldu!";
            return RedirectToAction("Index");
        }

        // GET: /Ilan/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Auth");

            var ilan = await _ilanService.GetByIdAsync(id);
            if (ilan == null)
                return NotFound();

            // Sadece kendi ilanını düzenleyebilsin
            if (ilan.KullaniciId != kullaniciId.Value)
            {
                TempData["HataMesaji"] = "Bu ilanı düzenleme yetkiniz yok!";
                return RedirectToAction("Index");
            }

            var model = new IlanCreateViewModel
            {
                IlanTuru = ilan.IlanTuru,
                Baslik = ilan.Baslik,
                Aciklama = ilan.Aciklama,
                Sehir = ilan.Sehir,
                Ilce = ilan.Ilce,
                ArananMevki = ilan.ArananMevki,
                MacTarihi = ilan.MacTarihi
            };

            ViewBag.IlanId = id;
            return View(model);
        }

        // POST: /Ilan/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IlanCreateViewModel model)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Auth");

            if (model.MacTarihi.HasValue && model.MacTarihi.Value < DateTime.Now)
            {
                ModelState.AddModelError("MacTarihi", "Maç tarihi geçmiş bir tarih olamaz.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.IlanId = id;
                return View(model);
            }

            var ilan = await _ilanService.GetByIdAsync(id);
            if (ilan == null)
                return NotFound();

            if (ilan.KullaniciId != kullaniciId.Value)
            {
                TempData["HataMesaji"] = "Bu ilanı düzenleme yetkiniz yok!";
                return RedirectToAction("Index");
            }

            ilan.IlanTuru = model.IlanTuru;
            ilan.Baslik = model.Baslik;
            ilan.Aciklama = model.Aciklama;
            ilan.Sehir = model.Sehir;
            ilan.Ilce = model.Ilce;
            ilan.ArananMevki = model.ArananMevki;
            ilan.MacTarihi = model.MacTarihi;

            await _ilanService.UpdateAsync(ilan);
            TempData["BasariMesaji"] = "İlan başarıyla güncellendi!";
            return RedirectToAction("Index");
        }

        // POST: /Ilan/Delete/5  (Soft Delete)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Auth");

            var ilan = await _ilanService.GetByIdAsync(id);
            if (ilan == null)
                return NotFound();

            if (ilan.KullaniciId != kullaniciId.Value)
            {
                TempData["HataMesaji"] = "Bu ilanı silme yetkiniz yok!";
                return RedirectToAction("Index");
            }

            await _ilanService.SoftDeleteAsync(id);
            TempData["BasariMesaji"] = "İlan başarıyla pasife alındı!";
            return RedirectToAction("MyIlanlar");
        }

        // GET: /Ilan/MyIlanlar - Kullanıcının kendi ilanları
        public async Task<IActionResult> MyIlanlar()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Auth");

            var ilanlar = await _ilanService.GetByKullaniciIdAsync(kullaniciId.Value);
            return View(ilanlar);
        }
    }
}
