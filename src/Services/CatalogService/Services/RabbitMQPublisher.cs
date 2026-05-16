using System.Text;
using System.Text.Json;
using CatalogService.Events;
using RabbitMQ.Client;

namespace CatalogService.Services;

public class RabbitMQPublisher
{
    private readonly IConfiguration _configuration;

    public RabbitMQPublisher(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task PublishProductCreatedAsync(
        ProductCreatedEvent productEvent)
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

        await channel.QueueDeclareAsync(
            queue: "product-created",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var json =
            JsonSerializer.Serialize(productEvent);

        var body =
            Encoding.UTF8.GetBytes(json);

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: "product-created",
            body: body);
    }
}