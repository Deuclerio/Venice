using Venice.Orders.Domain.Entities;

namespace Venice.Orders.Domain.Interfaces;

public interface IPedidoRepository : IRepository<Pedido>
{
    Task<Pedido?> GetByIdWithItensAsync(Guid id);
}

