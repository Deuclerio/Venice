using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Venice.Orders.Application.Commands;
using Venice.Orders.Application.DTOs;
using Venice.Orders.Application.Queries;

namespace Venice.Orders.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly IMediator _mediator;

    public PedidosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<PedidoResponseDto>> CriarPedido([FromBody] CriarPedidoDto dto)
    {
        var command = new CriarPedidoCommand
        {
            ClienteId = dto.ClienteId,
            Itens = dto.Itens.Select(i => new Application.DTOs.ItemPedidoDto
            {
                Produto = i.Produto,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario
            }).ToList()
        };

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(ObterPedido), new { id = result.Id }, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PedidoResponseDto>> ObterPedido(Guid id)
    {
        var query = new ObterPedidoPorIdQuery { Id = id };
        var result = await _mediator.Send(query);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}

