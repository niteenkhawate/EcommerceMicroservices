using InventoryService.Data;
using InventoryService.Events;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace InventoryService.Services;

public class OrderCreatedConsumer : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly IServiceScopeFactory _scopeFactory;

    public OrderCreatedConsumer(
        IConfiguration configuration,
        IServiceScopeFactory scopeFactory)
    {
        _configuration = configuration;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(
                _configuration
                    .GetConnectionString("rabbitmq")!)
        };

        var connection =
            await factory.CreateConnectionAsync();

        var channel =
            await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: "order-exchange",
            type: ExchangeType.Fanout,
            durable: true);

        await channel.QueueDeclareAsync(
            queue: "inventory-order-created",
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            queue: "inventory-order-created",
            exchange: "order-exchange",
            routingKey: "");

        var consumer =
            new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, args) =>
        {
            var body = args.Body.ToArray();

            var json =
                Encoding.UTF8.GetString(body);

            var order =
                JsonSerializer.Deserialize<OrderCreatedEvent>(json);

            using var scope =
                _scopeFactory.CreateScope();

            var db =
                scope.ServiceProvider
                .GetRequiredService<InventoryDbContext>();

            var inventory =
                await db.Inventories
                .FirstOrDefaultAsync(
                    x => x.ProductId == order!.ProductId);

            if (inventory != null)
            {
                inventory.Quantity -= order.Quantity;

                await db.SaveChangesAsync();

                Console.WriteLine(
                    $"Inventory updated: {inventory.Quantity}");
            }

            await channel.BasicAckAsync(
                args.DeliveryTag,
                false);
        };

        await channel.BasicConsumeAsync(
            queue: "inventory-order-created",
            autoAck: false,
            consumer: consumer);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }
}