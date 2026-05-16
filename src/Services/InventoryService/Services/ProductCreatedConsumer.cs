using InventoryService.Data;
using InventoryService.Events;
using InventoryService.Models;
using Microsoft.AspNetCore.Connections;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace InventoryService.Services;

public class ProductCreatedConsumer : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly IServiceScopeFactory _scopeFactory;

    public ProductCreatedConsumer(
        IConfiguration configuration,
        IServiceScopeFactory scopeFactory)
    {
        _configuration = configuration;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var rabbitConnection =
    _configuration.GetConnectionString("rabbitmq");

        if (string.IsNullOrEmpty(rabbitConnection))
        {
            throw new Exception(
                "RabbitMQ connection string not found");
        }

        var factory = new ConnectionFactory
        {
            Uri = new Uri(rabbitConnection)
        };

        var connection =
            await factory.CreateConnectionAsync();

        var channel =
            await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
    exchange: "product-exchange",
    type: ExchangeType.Fanout,
    durable: true);

        await channel.QueueDeclareAsync(
            queue: "inventory-product-created",
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            queue: "inventory-product-created",
            exchange: "product-exchange",
            routingKey: "");

        var consumer =
            new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, args) =>
        {
            var body = args.Body.ToArray();

            var json =
                Encoding.UTF8.GetString(body);

            var product =
                JsonSerializer.Deserialize<ProductCreatedEvent>(json);

            using var scope =
                _scopeFactory.CreateScope();

            var db =
                scope.ServiceProvider
                .GetRequiredService<InventoryDbContext>();

            db.Inventories.Add(
                new Inventory
                {
                    ProductId = product!.ProductId,
                    Quantity = 100
                });

            await db.SaveChangesAsync();

            Console.WriteLine(
                $"Inventory created for Product:{product.Name}");

            await channel.BasicAckAsync(
                args.DeliveryTag,
                false);
        };

        await channel.BasicConsumeAsync(
            queue: "inventory-product-created",
            autoAck: false,
            consumer: consumer);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }
}