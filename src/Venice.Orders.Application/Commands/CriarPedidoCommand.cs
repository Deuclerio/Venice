using MediatR;
using Venice.Orders.Application.DTOs;

namespace Venice.Orders.Application.Commands;

public class CriarPedidoCommand : IRequest<PedidoResponseDto>
{
    public Guid ClienteId { get; set; }
    public List<ItemPedidoDto> Itens { get; set; } = new();
}

