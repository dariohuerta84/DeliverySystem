namespace DeliverySystem.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Direccion { get; set; } = "";
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }

    public class Repartidor
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Telefono { get; set; } = "";
        public bool Disponible { get; set; } = true;
    }

    public enum EstadoPedido
    {
        Pendiente,
        Asignado,
        EnCamino,
        Entregado,
        Cancelado
    }

    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public int? RepartidorId { get; set; }
        public Repartidor? Repartidor { get; set; }
        public string Descripcion { get; set; } = "";
        public decimal Total { get; set; }
        public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaEntrega { get; set; }
    }
}
