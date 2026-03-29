using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public class DeliveryService
    {
        private static int _clienteIdCounter = 1;
        private static int _repartidorIdCounter = 1;
        private static int _pedidoIdCounter = 1;

        private static readonly List<Cliente> _clientes = new()
        {
            new Cliente { Id = _clienteIdCounter++, Nombre = "Ana García", Telefono = "987001001", Direccion = "Av. Larco 123, Miraflores" },
            new Cliente { Id = _clienteIdCounter++, Nombre = "Luis Pérez", Telefono = "987001002", Direccion = "Jr. de la Unión 456, Lima" }
        };

        private static readonly List<Repartidor> _repartidores = new()
        {
            new Repartidor { Id = _repartidorIdCounter++, Nombre = "Carlos Quispe", Telefono = "987002001", Disponible = true },
            new Repartidor { Id = _repartidorIdCounter++, Nombre = "José Mamani", Telefono = "987002002", Disponible = true }
        };

        private static readonly List<Pedido> _pedidos = new()
        {
            new Pedido
            {
                Id = _pedidoIdCounter++, ClienteId = 1, RepartidorId = null,
                Descripcion = "2x Hamburguesa + 1x Gaseosa", Total = 38.50m,
                Estado = EstadoPedido.Pendiente, FechaCreacion = DateTime.Now.AddMinutes(-15)
            }
        };

        // ---------- CLIENTES ----------
        public List<Cliente> GetClientes() => _clientes.OrderBy(c => c.Nombre).ToList();

        public Cliente? GetCliente(int id) => _clientes.FirstOrDefault(c => c.Id == id);

        public Cliente AddCliente(Cliente cliente)
        {
            cliente.Id = _clienteIdCounter++;
            cliente.FechaRegistro = DateTime.Now;
            _clientes.Add(cliente);
            return cliente;
        }

        // ---------- REPARTIDORES ----------
        public List<Repartidor> GetRepartidores() => _repartidores.OrderBy(r => r.Nombre).ToList();

        public List<Repartidor> GetRepartidoresDisponibles() =>
            _repartidores.Where(r => r.Disponible).OrderBy(r => r.Nombre).ToList();

        public Repartidor? GetRepartidor(int id) => _repartidores.FirstOrDefault(r => r.Id == id);

        public Repartidor AddRepartidor(Repartidor repartidor)
        {
            repartidor.Id = _repartidorIdCounter++;
            _repartidores.Add(repartidor);
            return repartidor;
        }

        // ---------- PEDIDOS ----------
        public List<Pedido> GetPedidos()
        {
            var pedidos = _pedidos.OrderByDescending(p => p.FechaCreacion).ToList();
            foreach (var p in pedidos)
            {
                p.Cliente = _clientes.FirstOrDefault(c => c.Id == p.ClienteId);
                p.Repartidor = p.RepartidorId.HasValue
                    ? _repartidores.FirstOrDefault(r => r.Id == p.RepartidorId)
                    : null;
            }
            return pedidos;
        }

        public Pedido? GetPedido(int id)
        {
            var p = _pedidos.FirstOrDefault(p => p.Id == id);
            if (p == null) return null;
            p.Cliente = _clientes.FirstOrDefault(c => c.Id == p.ClienteId);
            p.Repartidor = p.RepartidorId.HasValue
                ? _repartidores.FirstOrDefault(r => r.Id == p.RepartidorId)
                : null;
            return p;
        }

        public Pedido AddPedido(Pedido pedido)
        {
            pedido.Id = _pedidoIdCounter++;
            pedido.Estado = EstadoPedido.Pendiente;
            pedido.FechaCreacion = DateTime.Now;
            _pedidos.Add(pedido);
            return pedido;
        }

        public bool AsignarRepartidor(int pedidoId, int repartidorId)
        {
            var pedido = _pedidos.FirstOrDefault(p => p.Id == pedidoId);
            var repartidor = _repartidores.FirstOrDefault(r => r.Id == repartidorId);
            if (pedido == null || repartidor == null) return false;

            pedido.RepartidorId = repartidorId;
            pedido.Estado = EstadoPedido.Asignado;
            repartidor.Disponible = false;
            return true;
        }

        public bool CambiarEstado(int pedidoId, EstadoPedido nuevoEstado)
        {
            var pedido = _pedidos.FirstOrDefault(p => p.Id == pedidoId);
            if (pedido == null) return false;

            pedido.Estado = nuevoEstado;

            if (nuevoEstado == EstadoPedido.Entregado)
            {
                pedido.FechaEntrega = DateTime.Now;
                if (pedido.RepartidorId.HasValue)
                {
                    var repartidor = _repartidores.FirstOrDefault(r => r.Id == pedido.RepartidorId);
                    if (repartidor != null) repartidor.Disponible = true;
                }
            }
            return true;
        }

        // ---------- DASHBOARD ----------
        public DashboardStats GetStats() => new()
        {
            TotalClientes = _clientes.Count,
            TotalRepartidores = _repartidores.Count,
            PedidosPendientes = _pedidos.Count(p => p.Estado == EstadoPedido.Pendiente),
            PedidosEnCamino = _pedidos.Count(p => p.Estado == EstadoPedido.EnCamino || p.Estado == EstadoPedido.Asignado),
            PedidosEntregados = _pedidos.Count(p => p.Estado == EstadoPedido.Entregado),
            TotalPedidos = _pedidos.Count
        };
    }

    public class DashboardStats
    {
        public int TotalClientes { get; set; }
        public int TotalRepartidores { get; set; }
        public int PedidosPendientes { get; set; }
        public int PedidosEnCamino { get; set; }
        public int PedidosEntregados { get; set; }
        public int TotalPedidos { get; set; }
    }
}
