using Microsoft.AspNetCore.Connections;
using RabbitMQ.Client;
using Shared.Configurations;
using Shared.Messages;
using System.Text;
using System.Text.Json;

namespace Producer.Services
{
    public class RabbitMQService : IRabbitMQService
    {
        private readonly RabbitMQConfiguration _configuration;
        private readonly ConnectionFactory _factory;
        public RabbitMQService(RabbitMQConfiguration configuration)
        {
            _configuration = configuration;
            _factory = new ConnectionFactory
            {
                HostName = _configuration.Server,
                UserName = _configuration.Username,
                Password = _configuration.Password,

            };
        }
        public async Task Publish(CompetingConsumerMessage message)
        {
            using var ConnectionFactory = await _factory.CreateConnectionAsync();
            using var channel = await ConnectionFactory.CreateChannelAsync();
            await channel.QueueDeclareAsync(queue: _configuration.QueueName, durable: false, exclusive: false, autoDelete: false, arguments: null);

            for (int i = 1; i <= 7; i++)
            {
                message.Id = i;
                var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
                await channel.BasicPublishAsync("", _configuration.QueueName, false, body);
            }

        }
    }
}
