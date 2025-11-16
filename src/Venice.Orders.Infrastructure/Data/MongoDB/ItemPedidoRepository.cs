using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Venice.Orders.Domain.Entities;
using Venice.Orders.Domain.Interfaces;
using Venice.Orders.Infrastructure.Configuration;

namespace Venice.Orders.Infrastructure.Data.MongoDB;

public class ItemPedidoRepository : IItemPedidoRepository
{
    private readonly IMongoCollection<ItemPedido> _collection;

    public ItemPedidoRepository(MongoDbContext context, IOptions<MongoDbSettings> mongoDbSettings)
    {
        var collectionName = mongoDbSettings.Value.ItemPedidoCollectionName;
        _collection = context.GetCollection<ItemPedido>(collectionName);
    }

    public async Task<ItemPedido?> GetByIdAsync(Guid id)
    {
        var filter = Builders<ItemPedido>.Filter.Eq(x => x.Id, id);
        return await _collection.Find(filter).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<ItemPedido>> GetByPedidoIdAsync(Guid pedidoId)
    {
        var filter = Builders<ItemPedido>.Filter.Eq(x => x.PedidoId, pedidoId);
        return await _collection.Find(filter).ToListAsync();
    }

    public async Task<ItemPedido> AddAsync(ItemPedido entity)
    {
        await _collection.InsertOneAsync(entity);
        return entity;
    }

    public async Task AddRangeAsync(IEnumerable<ItemPedido> itens)
    {
        await _collection.InsertManyAsync(itens);
    }

    public async Task UpdateAsync(ItemPedido entity)
    {
        var filter = Builders<ItemPedido>.Filter.Eq(x => x.Id, entity.Id);
        await _collection.ReplaceOneAsync(filter, entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        var filter = Builders<ItemPedido>.Filter.Eq(x => x.Id, id);
        await _collection.DeleteOneAsync(filter);
    }
}

