using OrderService.Abstractions;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace OrderService.Services;

public class RabbitMQEventBus : IEventBus
{
    private readonly IConfiguration _configuration;

    public RabbitMQEventBus(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task PublishAsync<T>(T message)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(
                _configuration.GetConnectionString(
                    "rabbitmq")!)
        };

        using var connection =
            await factory.CreateConnectionAsync();

        using var channel =
            await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: "order-exchange",
            type: ExchangeType.Fanout,
            durable: true);

        var json =
            JsonSerializer.Serialize(message);

        var body =
            Encoding.UTF8.GetBytes(json);

        await channel.BasicPublishAsync(
            exchange: "order-exchange",
            routingKey: "",
            body: body);
    }
}