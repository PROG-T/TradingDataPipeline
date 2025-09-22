


using StackExchange.Redis;
using System.Text.Json;

namespace Shared.Services
{
    public class RedisMessageBus : IMessageBus
    {
        private readonly IDatabase _database;
        private readonly ISubscriber _subscriber;
        public RedisMessageBus(IConnectionMultiplexer connectionMultiplexer)
        {
            _database = connectionMultiplexer.GetDatabase();    
            _subscriber = connectionMultiplexer.GetSubscriber();

            
        }
        public async  Task PublishAsync<T>(string topic, T message)
        {
            var json = JsonSerializer.Serialize(message);
            await _subscriber.PublishAsync(topic, json);
        }

        public async Task SubscribeAsync<T>(string topic, Func<T, Task> handler)
        {
            await _subscriber.SubscribeAsync(topic, 
                async (channel, message ) => 
                { 
                    var obj = JsonSerializer.Deserialize<T>(message);
                    if (obj != null) 
                    {
                        await handler(obj);
                    }
                });
        }
    }
}
