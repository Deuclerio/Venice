using Venice.Orders.Domain.Interfaces;

namespace Venice.Orders.Infrastructure.Services;

/// <summary>
/// Implementação vazia do cache para uso quando Redis não está disponível (desenvolvimento)
/// </summary>
public class NoOpCacheService : ICacheService
{
    public Task<T?> GetAsync<T>(string key)
    {
        return Task.FromResult<T?>(default);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan expiration)
    {
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key)
    {
        return Task.CompletedTask;
    }
}

