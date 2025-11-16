namespace Venice.Orders.Infrastructure.Configuration;

public class CacheSettings
{
    public const string SectionName = "Cache";
    
    public int DefaultTtlMinutes { get; set; } = 2;
    public string PedidoCacheKeyPrefix { get; set; } = "pedido";
}

