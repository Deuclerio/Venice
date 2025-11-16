namespace Venice.Orders.Infrastructure.Configuration;

public class MongoDbSettings
{
    public const string SectionName = "MongoDB";
    
    public string DatabaseName { get; set; } = "VeniceOrders";
    public string ItemPedidoCollectionName { get; set; } = "ItensPedido";
}

