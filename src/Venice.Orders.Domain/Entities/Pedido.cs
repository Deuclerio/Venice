namespace Venice.Orders.Domain.Entities;

public class Pedido
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public DateTime Data { get; set; }
    public StatusPedido Status { get; set; }
}

public enum StatusPedido
{
    Pendente = 1,
    Processando = 2,
    Concluido = 3,
    Cancelado = 4
}

