using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using Venice.Orders.Application.Queries;
using Venice.Orders.Domain.Entities;
using Venice.Orders.Domain.Interfaces;
using Venice.Orders.Infrastructure.Configuration;
using Xunit;

namespace Venice.Orders.Tests.Queries;

public class ObterPedidoPorIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_DeveRetornarPedidoQuandoExiste()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var clienteId = Guid.NewGuid();

        var pedido = new Pedido
        {
            Id = pedidoId,
            ClienteId = clienteId,
            Data = DateTime.UtcNow,
            Status = StatusPedido.Pendente
        };

        var itens = new List<ItemPedido>
        {
            new ItemPedido
            {
                Id = Guid.NewGuid(),
                PedidoId = pedidoId,
                Produto = "Produto Teste",
                Quantidade = 2,
                PrecoUnitario = 10.50m
            }
        };

        var pedidoRepositoryMock = new Mock<IPedidoRepository>();
        var itemPedidoRepositoryMock = new Mock<IItemPedidoRepository>();
        var cacheServiceMock = new Mock<ICacheService>();

        pedidoRepositoryMock
            .Setup(x => x.GetByIdAsync(pedidoId))
            .ReturnsAsync(pedido);

        itemPedidoRepositoryMock
            .Setup(x => x.GetByPedidoIdAsync(pedidoId))
            .ReturnsAsync(itens);

        cacheServiceMock
            .Setup(x => x.GetAsync<Application.DTOs.PedidoResponseDto>(It.IsAny<string>()))
            .ReturnsAsync((Application.DTOs.PedidoResponseDto?)null);

        var cacheSettings = new CacheSettings
        {
            DefaultTtlMinutes = 2,
            PedidoCacheKeyPrefix = "pedido"
        };
        var cacheSettingsOptions = Options.Create(cacheSettings);

        var handler = new ObterPedidoPorIdQueryHandler(
            pedidoRepositoryMock.Object,
            itemPedidoRepositoryMock.Object,
            cacheServiceMock.Object,
            cacheSettingsOptions);

        var query = new ObterPedidoPorIdQuery { Id = pedidoId };

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(pedidoId);
        result.ClienteId.Should().Be(clienteId);
        result.Itens.Should().HaveCount(1);
        result.Itens.First().Produto.Should().Be("Produto Teste");

        cacheServiceMock.Verify(x => x.GetAsync<Application.DTOs.PedidoResponseDto>(It.Is<string>(s => s.StartsWith("pedido:"))), Times.Once);
        cacheServiceMock.Verify(x => x.SetAsync(
            It.Is<string>(s => s.StartsWith("pedido:")), 
            It.IsAny<Application.DTOs.PedidoResponseDto>(), 
            It.Is<TimeSpan>(t => t.TotalMinutes == 2)), Times.Once);
    }
}

