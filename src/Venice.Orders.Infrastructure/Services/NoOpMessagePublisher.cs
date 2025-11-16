using Venice.Orders.Domain.Interfaces;

namespace Venice.Orders.Infrastructure.Services;

/// <summary>
/// Implementação vazia do message publisher para uso quando RabbitMQ não está disponível (desenvolvimento)
/// </summary>
public class NoOpMessagePublisher : IMessagePublisher
{
    public Task PublishAsync<T>(T message, string queueName)
    {
        // Em desenvolvimento, apenas loga que a mensagem seria publicada
        return Task.CompletedTask;
    }
}

