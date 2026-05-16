using CatalogService.Abstractions;
using CatalogService.Events;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json; 

namespace CatalogService.Services;

public class RabbitMQEventBus : IEventBus
{
    private readonly IConfiguration _configuration;

    public RabbitMQEventBus(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task PublishAsync<T>(T message)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(
                _configuration.GetConnectionString("rabbitmq")!)
        };

        using var connection =
            await factory.CreateConnectionAsync();

        using var channel =
            await connection.CreateChannelAsync();

        var arguments = new Dictionary<string, object?>
{
    { "x-dead-letter-exchange", "" },
    { "x-dead-letter-routing-key", "product-created-dlq" }
};

        await channel.QueueDeclareAsync(
            queue: "product-created",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: arguments);

        await channel.QueueDeclareAsync(
            queue: "product-created-dlq",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var json = JsonSerializer.Serialize(message);

        var body = Encoding.UTF8.GetBytes(json);

        var properties = new BasicProperties
        {
            Persistent = true
        };

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: "product-created",
            mandatory: false,
            basicProperties: properties,
            body: body);
    }
}