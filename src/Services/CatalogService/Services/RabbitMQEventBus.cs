using CatalogService.Abstractions;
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

        // Create exchange
        await channel.ExchangeDeclareAsync(
            exchange: "product-exchange",
            type: ExchangeType.Fanout,
            durable: true);

        var json =
            JsonSerializer.Serialize(message);

        var body =
            Encoding.UTF8.GetBytes(json);

        var properties = new BasicProperties
        {
            Persistent = true
        };

        // Publish to exchange
        await channel.BasicPublishAsync(
            exchange: "product-exchange",
            routingKey: "",
            mandatory: false,
            basicProperties: properties,
            body: body);
    }
}