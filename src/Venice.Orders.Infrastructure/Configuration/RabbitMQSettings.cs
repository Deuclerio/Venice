namespace Venice.Orders.Infrastructure.Configuration;

public class RabbitMQSettings
{
    public const string SectionName = "RabbitMQ";
    
    public string ExchangeName { get; set; } = "venice.orders";
    public string PedidoCriadoRoutingKey { get; set; } = "pedido.criado";
}

