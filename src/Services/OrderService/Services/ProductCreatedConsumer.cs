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

        var consumer =
            new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, args) =>
        {
            try
            {
                var body = args.Body.ToArray();

                var json = Encoding.UTF8.GetString(body);

                var product = JsonSerializer.Deserialize<ProductCreatedEvent>(json);

                Console.WriteLine(
                    $"Received Product: {product?.Name}");

                // Simulate processing work
                await Task.Delay(1000);

                // Success → acknowledge message
                await channel.BasicAckAsync(
                    deliveryTag: args.DeliveryTag,
                    multiple: false);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Error: {ex.Message}");

                // Failure → return message to queue
                await channel.BasicRejectAsync(
                    deliveryTag: args.DeliveryTag,
                    requeue: false);
            }
        };

        await channel.BasicConsumeAsync(
            queue: "product-created",
            autoAck: false,
            consumer: consumer);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }
}