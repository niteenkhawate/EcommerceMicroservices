using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using OrderService.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OrderService.Services;

public class ProductCreatedConsumer : BackgroundService
{
    private readonly IConfiguration _configuration;

    public ProductCreatedConsumer(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var connectionString =
            _configuration.GetConnectionString("rabbitmq");

        var factory = new ConnectionFactory
        {
            Uri = new Uri(connectionString!)
        };

        var connection =
            await factory.CreateConnectionAsync();

        var channel =
            await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "product-created",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var consumer =
            new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, args) =>
        {
            var body =
                args.Body.ToArray();

            var json =
                Encoding.UTF8.GetString(body);

            var product =
                JsonSerializer.Deserialize<ProductCreatedEvent>(
                    json);

            Console.WriteLine(
                $"Received Product: {product?.Name}");

            await Task.CompletedTask;
        };

        await channel.BasicConsumeAsync(
            queue: "product-created",
            autoAck: true,
            consumer: consumer);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }
}