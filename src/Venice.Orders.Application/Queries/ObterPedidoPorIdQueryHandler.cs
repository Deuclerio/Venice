using MediatR;
using Microsoft.Extensions.Options;
using Venice.Orders.Application.DTOs;
using Venice.Orders.Domain.Interfaces;
using Venice.Orders.Infrastructure.Configuration;

namespace Venice.Orders.Application.Queries;

public class ObterPedidoPorIdQueryHandler : IRequestHandler<ObterPedidoPorIdQuery, PedidoResponseDto?>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IItemPedidoRepository _itemPedidoRepository;
    private readonly ICacheService _cacheService;
    private readonly CacheSettings _cacheSettings;

    public ObterPedidoPorIdQueryHandler(
        IPedidoRepository pedidoRepository,
        IItemPedidoRepository itemPedidoRepository,
        ICacheService cacheService,
        IOptions<CacheSettings> cacheSettings)
    {
        _pedidoRepository = pedidoRepository;
        _itemPedidoRepository = itemPedidoRepository;
        _cacheService = cacheService;
        _cacheSettings = cacheSettings.Value;
    }

    public async Task<PedidoResponseDto?> Handle(ObterPedidoPorIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"{_cacheSettings.PedidoCacheKeyPrefix}:{request.Id}";
        var cached = await _cacheService.GetAsync<PedidoResponseDto>(cacheKey);
        
        if (cached != null)
        {
            return cached;
        }

        var pedido = await _pedidoRepository.GetByIdAsync(request.Id);
        if (pedido == null)
        {
            return null;
        }

        var itens = await _itemPedidoRepository.GetByPedidoIdAsync(request.Id);

        var response = new PedidoResponseDto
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

        await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(_cacheSettings.DefaultTtlMinutes));

        return response;
    }
}

