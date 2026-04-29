using ExcuseMeSingleton.Models;
using ExcuseMeSingleton.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ExcuseMeSingleton.Controllers
{
    public class HomeController : Controller
    {
        private readonly IExcuseService _excuseService;

        public HomeController(IExcuseService excuseService)
        {
            _excuseService = excuseService;
        }

        public IActionResult Index()
        {
            var excuse = _excuseService.GetRandomExcuse();
            ViewBag.ViewCount = _excuseService.GetViewCount();
            return View(excuse);
        }

        [HttpGet]
        public IActionResult GetRandom()
        {
            var excuse = _excuseService.GetRandomExcuse();
            return Json(new
            {
                description = excuse.Description,
                category = excuse.Category.ToString(),
                viewCount = _excuseService.GetViewCount()
            });
        }

    }
}
