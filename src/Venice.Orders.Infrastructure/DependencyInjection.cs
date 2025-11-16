using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Venice.Orders.Domain.Interfaces;
using Venice.Orders.Infrastructure.Configuration;
using Venice.Orders.Infrastructure.Data.MongoDB;
using Venice.Orders.Infrastructure.Data.SqlServer;
using Venice.Orders.Infrastructure.Services;

namespace Venice.Orders.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // SQL Server
        var sqlConnectionString = configuration.GetConnectionString("SqlServer");
        services.AddDbContext<OrdersDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<IPedidoRepository, PedidoRepository>();

        // MongoDB
        services.Configure<MongoDbSettings>(configuration.GetSection(MongoDbSettings.SectionName));
        var mongoDbSettings = configuration.GetSection(MongoDbSettings.SectionName).Get<MongoDbSettings>() ?? new MongoDbSettings();
        
        var mongoConnectionString = configuration.GetConnectionString("MongoDB");
        services.AddSingleton<MongoDbContext>(sp =>
            new MongoDbContext(mongoConnectionString!, mongoDbSettings.DatabaseName));
        services.AddScoped<IItemPedidoRepository, ItemPedidoRepository>();

        // Redis - Tenta conectar, se falhar usa cache NoOp
        var redisConnectionString = configuration.GetConnectionString("Redis");
        services.AddScoped<ICacheService>(sp =>
        {
            try
            {
                var redis = ConnectionMultiplexer.Connect(redisConnectionString!);
                if (redis.IsConnected)
                {
                    return new RedisCacheService(redis);
                }
            }
            catch
            {
                // Redis não disponível - usa cache NoOp
            }
            return new NoOpCacheService();
        });

        // RabbitMQ - Tenta conectar, se falhar usa NoOp
        services.Configure<RabbitMQSettings>(configuration.GetSection(RabbitMQSettings.SectionName));
        var rabbitMQSettings = configuration.GetSection(RabbitMQSettings.SectionName).Get<RabbitMQSettings>() ?? new RabbitMQSettings();
        
        var rabbitMQConnectionString = configuration.GetConnectionString("RabbitMQ");
        services.AddSingleton<IMessagePublisher>(sp =>
        {
            try
            {
                return new RabbitMQMessagePublisher(rabbitMQConnectionString!, rabbitMQSettings.ExchangeName);
            }
            catch
            {
                // RabbitMQ não disponível - usa NoOp
                return new NoOpMessagePublisher();
            }
        });

        // Cache Settings
        services.Configure<CacheSettings>(configuration.GetSection(CacheSettings.SectionName));

        return services;
    }
}

