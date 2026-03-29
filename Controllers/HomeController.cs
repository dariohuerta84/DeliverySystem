using DeliverySystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeliverySystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly DeliveryService _service;
        public HomeController(DeliveryService service) => _service = service;

        public IActionResult Index()
        {
            ViewBag.Stats = _service.GetStats();
            ViewBag.UltimosPedidos = _service.GetPedidos().Take(5).ToList();
            return View();
        }
    }
}
