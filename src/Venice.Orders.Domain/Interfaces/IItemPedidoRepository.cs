using Venice.Orders.Domain.Entities;

namespace Venice.Orders.Domain.Interfaces;

public interface IItemPedidoRepository : IRepository<ItemPedido>
{
    Task<IEnumerable<ItemPedido>> GetByPedidoIdAsync(Guid pedidoId);
    Task AddRangeAsync(IEnumerable<ItemPedido> itens);
}

