using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeliverySystem.Controllers
{
    public class PedidosController : Controller
    {
        private readonly DeliveryService _service;
        public PedidosController(DeliveryService service) => _service = service;

        public IActionResult Index()
        {
            var pedidos = _service.GetPedidos();
            return View(pedidos);
        }

        public IActionResult Create()
        {
            ViewBag.Clientes = _service.GetClientes();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Pedido pedido)
        {
            if (pedido.ClienteId == 0 || string.IsNullOrWhiteSpace(pedido.Descripcion))
            {
                ViewBag.Clientes = _service.GetClientes();
                ModelState.AddModelError("", "Complete todos los campos.");
                return View(pedido);
            }
            _service.AddPedido(pedido);
            TempData["Success"] = "Pedido creado correctamente.";
            return RedirectToAction("Index");
        }

        public IActionResult Asignar(int id)
        {
            var pedido = _service.GetPedido(id);
            if (pedido == null) return NotFound();
            ViewBag.Repartidores = _service.GetRepartidoresDisponibles();
            return View(pedido);
        }

        [HttpPost]
        public IActionResult Asignar(int pedidoId, int repartidorId)
        {
            _service.AsignarRepartidor(pedidoId, repartidorId);
            TempData["Success"] = "Repartidor asignado correctamente.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CambiarEstado(int id, EstadoPedido estado)
        {
            _service.CambiarEstado(id, estado);
            TempData["Success"] = "Estado actualizado.";
            return RedirectToAction("Index");
        }

        public IActionResult Detalle(int id)
        {
            var pedido = _service.GetPedido(id);
            if (pedido == null) return NotFound();
            return View(pedido);
        }
    }
}
