using Microsoft.AspNetCore.Mvc;
using MatchUp.Business.Services;

namespace MatchUp.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IIlanService _ilanService;

        public HomeController(IIlanService ilanService)
        {
            _ilanService = ilanService;
        }

        public async Task<IActionResult> Index()
        {
            var sonIlanlar = await _ilanService.GetAllActiveAsync();
            // Son 6 ilanı ana sayfada göster
            ViewBag.SonIlanlar = sonIlanlar.Take(6).ToList();
            return View();
        }
    }
}
