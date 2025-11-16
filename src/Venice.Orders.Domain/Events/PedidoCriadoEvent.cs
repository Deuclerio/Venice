using Venice.Orders.Domain.Entities;

namespace Venice.Orders.Domain.Events;

public class PedidoCriadoEvent
{
    public Guid PedidoId { get; set; }
    public Guid ClienteId { get; set; }
    public DateTime Data { get; set; }
    public StatusPedido Status { get; set; }
    public List<ItemPedidoEvent> Itens { get; set; } = new();
}

public class ItemPedidoEvent
{
    public string Produto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
}

