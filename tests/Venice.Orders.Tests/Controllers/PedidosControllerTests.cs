using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Venice.Orders.Api.Controllers;
using Venice.Orders.Application.Commands;
using Venice.Orders.Application.DTOs;
using Venice.Orders.Application.Queries;
using Xunit;

namespace Venice.Orders.Tests.Controllers;

public class PedidosControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly PedidosController _controller;

    public PedidosControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new PedidosController(_mediatorMock.Object);
    }

    [Fact]
    public async Task CriarPedido_DeveRetornarCreatedAtAction_QuandoPedidoCriadoComSucesso()
    {
        // Arrange
        var clienteId = Guid.NewGuid();
        var pedidoId = Guid.NewGuid();
        var dto = new CriarPedidoDto
        {
            ClienteId = clienteId,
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

        var responseDto = new PedidoResponseDto
        {
            Id = pedidoId,
            ClienteId = clienteId,
            Data = DateTime.UtcNow,
            Status = "Pendente",
            Itens = new List<ItemPedidoResponseDto>
            {
                new ItemPedidoResponseDto
                {
                    Produto = "Produto Teste",
                    Quantidade = 2,
                    PrecoUnitario = 10.50m
                }
            }
        };

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<CriarPedidoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(responseDto);

        // Act
        var result = await _controller.CriarPedido(dto);

        // Assert
        result.Should().NotBeNull();
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        
        var createdAtResult = result.Result as CreatedAtActionResult;
        createdAtResult!.ActionName.Should().Be(nameof(PedidosController.ObterPedido));
        createdAtResult.RouteValues!["id"].Should().Be(pedidoId);
        createdAtResult.Value.Should().BeEquivalentTo(responseDto);

        _mediatorMock.Verify(
            x => x.Send(It.Is<CriarPedidoCommand>(c => 
                c.ClienteId == clienteId && 
                c.Itens.Count == 1 &&
                c.Itens.First().Produto == "Produto Teste"),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CriarPedido_DeveMapearDtoParaCommand_Corretamente()
    {
        // Arrange
        var clienteId = Guid.NewGuid();
        var pedidoId = Guid.NewGuid();
        var dto = new CriarPedidoDto
        {
            ClienteId = clienteId,
            Itens = new List<ItemPedidoDto>
            {
                new ItemPedidoDto { Produto = "Produto 1", Quantidade = 1, PrecoUnitario = 100m },
                new ItemPedidoDto { Produto = "Produto 2", Quantidade = 3, PrecoUnitario = 50m }
            }
        };

        var responseDto = new PedidoResponseDto
        {
            Id = pedidoId,
            ClienteId = clienteId,
            Data = DateTime.UtcNow,
            Status = "Pendente",
            Itens = new List<ItemPedidoResponseDto>()
        };

        CriarPedidoCommand? capturedCommand = null;
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<CriarPedidoCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<PedidoResponseDto>, CancellationToken>((cmd, ct) => 
            {
                capturedCommand = cmd as CriarPedidoCommand;
            })
            .ReturnsAsync(responseDto);

        // Act
        await _controller.CriarPedido(dto);

        // Assert
        capturedCommand.Should().NotBeNull();
        capturedCommand!.ClienteId.Should().Be(clienteId);
        capturedCommand.Itens.Should().HaveCount(2);
        capturedCommand.Itens[0].Produto.Should().Be("Produto 1");
        capturedCommand.Itens[0].Quantidade.Should().Be(1);
        capturedCommand.Itens[0].PrecoUnitario.Should().Be(100m);
        capturedCommand.Itens[1].Produto.Should().Be("Produto 2");
        capturedCommand.Itens[1].Quantidade.Should().Be(3);
        capturedCommand.Itens[1].PrecoUnitario.Should().Be(50m);
    }

    [Fact]
    public async Task ObterPedido_DeveRetornarOk_QuandoPedidoEncontrado()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var responseDto = new PedidoResponseDto
        {
            Id = pedidoId,
            ClienteId = Guid.NewGuid(),
            Data = DateTime.UtcNow,
            Status = "Pendente",
            Itens = new List<ItemPedidoResponseDto>()
        };

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<ObterPedidoPorIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(responseDto);

        // Act
        var result = await _controller.ObterPedido(pedidoId);

        // Assert
        result.Should().NotBeNull();
        result.Result.Should().BeOfType<OkObjectResult>();
        
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(responseDto);

        _mediatorMock.Verify(
            x => x.Send(It.Is<ObterPedidoPorIdQuery>(q => q.Id == pedidoId), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ObterPedido_DeveRetornarNotFound_QuandoPedidoNaoEncontrado()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<ObterPedidoPorIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PedidoResponseDto?)null);

        // Act
        var result = await _controller.ObterPedido(pedidoId);

        // Assert
        result.Should().NotBeNull();
        result.Result.Should().BeOfType<NotFoundResult>();

        _mediatorMock.Verify(
            x => x.Send(It.Is<ObterPedidoPorIdQuery>(q => q.Id == pedidoId), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ObterPedido_DeveCriarQueryComIdCorreto()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var responseDto = new PedidoResponseDto
        {
            Id = pedidoId,
            ClienteId = Guid.NewGuid(),
            Data = DateTime.UtcNow,
            Status = "Pendente",
            Itens = new List<ItemPedidoResponseDto>()
        };

        ObterPedidoPorIdQuery? capturedQuery = null;
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<ObterPedidoPorIdQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<PedidoResponseDto?>, CancellationToken>((q, ct) => 
            {
                capturedQuery = q as ObterPedidoPorIdQuery;
            })
            .ReturnsAsync(responseDto);

        // Act
        await _controller.ObterPedido(pedidoId);

        // Assert
        capturedQuery.Should().NotBeNull();
        capturedQuery!.Id.Should().Be(pedidoId);
    }
}

