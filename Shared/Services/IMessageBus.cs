
namespace Shared.Services
{
    public interface IMessageBus
    {
        Task PublishAsync<T>(string topic, T message);
        Task SubscribeAsync<T>(string topic, Func<T, Task> handler);
    }
}
