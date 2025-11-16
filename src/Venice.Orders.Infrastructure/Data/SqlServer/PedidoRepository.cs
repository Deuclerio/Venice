using Microsoft.EntityFrameworkCore;
using Venice.Orders.Domain.Entities;
using Venice.Orders.Domain.Interfaces;

namespace Venice.Orders.Infrastructure.Data.SqlServer;

public class PedidoRepository : IPedidoRepository
{
    private readonly OrdersDbContext _context;

    public PedidoRepository(OrdersDbContext context)
    {
        _context = context;
    }

    public async Task<Pedido?> GetByIdAsync(Guid id)
    {
        return await _context.Pedidos.FindAsync(id);
    }

    public async Task<Pedido?> GetByIdWithItensAsync(Guid id)
    {
        return await _context.Pedidos.FindAsync(id);
    }

    public async Task<Pedido> AddAsync(Pedido entity)
    {
        await _context.Pedidos.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Pedido entity)
    {
        _context.Pedidos.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.Pedidos.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

