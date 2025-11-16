using MediatR;
using Venice.Orders.Application.DTOs;

namespace Venice.Orders.Application.Queries;

public class ObterPedidoPorIdQuery : IRequest<PedidoResponseDto?>
{
    public Guid Id { get; set; }
}

