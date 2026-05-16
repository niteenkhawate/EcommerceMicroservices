namespace CatalogService.Abstractions;

public interface IEventBus
{
    Task PublishAsync<T>(T message);
}