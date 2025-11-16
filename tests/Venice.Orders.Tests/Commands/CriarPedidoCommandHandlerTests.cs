using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using Venice.Orders.Application.Commands;
using Venice.Orders.Application.DTOs;
using Venice.Orders.Domain.Entities;
using Venice.Orders.Domain.Interfaces;
using Venice.Orders.Infrastructure.Configuration;
using Xunit;

namespace Venice.Orders.Tests.Commands;

public class CriarPedidoCommandHandlerTests
{
    [Fact]
    public async Task Handle_DeveCriarPedidoComSucesso()
    {
        // Arrange
        var pedidoRepositoryMock = new Mock<IPedidoRepository>();
        var itemPedidoRepositoryMock = new Mock<IItemPedidoRepository>();
        var messagePublisherMock = new Mock<IMessagePublisher>();
        
        var rabbitMQSettings = new RabbitMQSettings
        {
            ExchangeName = "venice.orders",
            PedidoCriadoRoutingKey = "pedido.criado"
        };
        var rabbitMQSettingsOptions = Options.Create(rabbitMQSettings);

        var handler = new CriarPedidoCommandHandler(
            pedidoRepositoryMock.Object,
            itemPedidoRepositoryMock.Object,
            messagePublisherMock.Object,
            rabbitMQSettingsOptions);

        var command = new CriarPedidoCommand
        {
            ClienteId = Guid.NewGuid(),
            Itens = new List<ItemPedidoDto>
            {
                new ItemPedidoDto
                {
                    Produto = "Produto Teste",
                    Quantidade = 2,
                    PrecoUnitario = 10.50m
                }
            }
        };

        pedidoRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Pedido>()))
            .ReturnsAsync((Pedido p) => p);

        itemPedidoRepositoryMock
            .Setup(x => x.AddRangeAsync(It.IsAny<IEnumerable<ItemPedido>>()))
            .Returns(Task.CompletedTask);

        messagePublisherMock
            .Setup(x => x.PublishAsync(It.IsAny<object>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.ClienteId.Should().Be(command.ClienteId);
        result.Itens.Should().HaveCount(1);
        result.Itens.First().Produto.Should().Be("Produto Teste");
        result.Status.Should().Be(StatusPedido.Pendente.ToString());

        pedidoRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Pedido>()), Times.Once);
        itemPedidoRepositoryMock.Verify(x => x.AddRangeAsync(It.IsAny<IEnumerable<ItemPedido>>()), Times.Once);
        messagePublisherMock.Verify(x => x.PublishAsync(It.IsAny<object>(), It.Is<string>(s => s == "pedido.criado")), Times.Once);
    }
}

