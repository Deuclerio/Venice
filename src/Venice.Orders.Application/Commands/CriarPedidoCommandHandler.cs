using MediatR;
using Microsoft.Extensions.Options;
using Venice.Orders.Application.DTOs;
using Venice.Orders.Domain.Entities;
using Venice.Orders.Domain.Events;
using Venice.Orders.Domain.Interfaces;
using Venice.Orders.Infrastructure.Configuration;

namespace Venice.Orders.Application.Commands;

public class CriarPedidoCommandHandler : IRequestHandler<CriarPedidoCommand, PedidoResponseDto>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IItemPedidoRepository _itemPedidoRepository;
    private readonly IMessagePublisher _messagePublisher;
    private readonly RabbitMQSettings _rabbitMQSettings;

    public CriarPedidoCommandHandler(
        IPedidoRepository pedidoRepository,
        IItemPedidoRepository itemPedidoRepository,
        IMessagePublisher messagePublisher,
        IOptions<RabbitMQSettings> rabbitMQSettings)
    {
        _pedidoRepository = pedidoRepository;
        _itemPedidoRepository = itemPedidoRepository;
        _messagePublisher = messagePublisher;
        _rabbitMQSettings = rabbitMQSettings.Value;
    }

    public async Task<PedidoResponseDto> Handle(CriarPedidoCommand request, CancellationToken cancellationToken)
    {
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = request.ClienteId,
            Data = DateTime.UtcNow,
            Status = StatusPedido.Pendente
        };

        await _pedidoRepository.AddAsync(pedido);

        var itens = request.Itens.Select(item => new ItemPedido
        {
            Id = Guid.NewGuid(),
            PedidoId = pedido.Id,
            Produto = item.Produto,
            Quantidade = item.Quantidade,
            PrecoUnitario = item.PrecoUnitario
        }).ToList();

        await _itemPedidoRepository.AddRangeAsync(itens);

        var evento = new PedidoCriadoEvent
        {
            PedidoId = pedido.Id,
            ClienteId = pedido.ClienteId,
            Data = pedido.Data,
            Status = pedido.Status,
            Itens = itens.Select(i => new ItemPedidoEvent
            {
                Produto = i.Produto,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario
            }).ToList()
        };

        await _messagePublisher.PublishAsync(evento, _rabbitMQSettings.PedidoCriadoRoutingKey);

        return new PedidoResponseDto
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            Data = pedido.Data,
            Status = pedido.Status.ToString(),
            Itens = itens.Select(i => new ItemPedidoResponseDto
            {
                Produto = i.Produto,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario
            }).ToList()
        };
    }
}

