namespace Venice.Orders.Application.DTOs;

public class PedidoResponseDto
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public DateTime Data { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<ItemPedidoResponseDto> Itens { get; set; } = new();
}

public class ItemPedidoResponseDto
{
    public string Produto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
}

