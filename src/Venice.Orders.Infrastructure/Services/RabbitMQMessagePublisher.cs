using RabbitMQ.Client;
using System.Text;
using Newtonsoft.Json;
using Venice.Orders.Domain.Interfaces;

namespace Venice.Orders.Infrastructure.Services;

public class RabbitMQMessagePublisher : IMessagePublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly string _exchangeName;

    public RabbitMQMessagePublisher(string connectionString, string exchangeName = "venice.orders")
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(connectionString)
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _exchangeName = exchangeName;

        _channel.ExchangeDeclare(exchangeName, ExchangeType.Topic, durable: true);
    }

    public async Task PublishAsync<T>(T message, string queueName)
    {
        var routingKey = queueName;
        var json = JsonConvert.SerializeObject(message);
        var body = Encoding.UTF8.GetBytes(json);

        _channel.BasicPublish(
            exchange: _exchangeName,
            routingKey: routingKey,
            basicProperties: null,
            body: body);

        await Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
    }
}

