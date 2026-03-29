using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeliverySystem.Controllers
{
    public class RepartidoresController : Controller
    {
        private readonly DeliveryService _service;
        public RepartidoresController(DeliveryService service) => _service = service;

        public IActionResult Index()
        {
            var repartidores = _service.GetRepartidores();
            return View(repartidores);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Repartidor repartidor)
        {
            if (string.IsNullOrWhiteSpace(repartidor.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre es requerido.");
                return View(repartidor);
            }
            _service.AddRepartidor(repartidor);
            TempData["Success"] = $"Repartidor '{repartidor.Nombre}' registrado.";
            return RedirectToAction("Index");
        }
    }
}
