using Microsoft.AspNetCore.Connections;
using RabbitMQ.Client;
using Shared.Configurations;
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
        public async Task Publish<T>(T message, string bindingKey)
        {
            using var ConnectionFactory = await _factory.CreateConnectionAsync();
            using var channel = await ConnectionFactory.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(exchange: _configuration.ExchangeName, ExchangeType.Direct);
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            await channel.BasicPublishAsync(exchange: _configuration.ExchangeName, routingKey: bindingKey, false, body);
        
        }
    }
}
