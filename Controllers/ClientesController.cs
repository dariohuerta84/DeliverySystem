using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeliverySystem.Controllers
{
    public class ClientesController : Controller
    {
        private readonly DeliveryService _service;
        public ClientesController(DeliveryService service) => _service = service;

        public IActionResult Index()
        {
            var clientes = _service.GetClientes();
            return View(clientes);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre es requerido");
                return View(cliente);
            }
            _service.AddCliente(cliente);
            TempData["Success"] = $"Cliente '{cliente.Nombre}' registrado correctamente.";
            return RedirectToAction("Index");
        }
    }
}
