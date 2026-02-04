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
        public async Task Publish<T>(T message)
        {
            using var ConnectionFactory = await _factory.CreateConnectionAsync();
            using var channel = await ConnectionFactory.CreateChannelAsync();
            await channel.QueueDeclareAsync(queue: _configuration.QueueName, durable: false, exclusive: false, autoDelete: false, arguments: null);
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            await channel.BasicPublishAsync("", _configuration.QueueName, false, body);
            // channel.BasicReturnAsync += (_, args) =>
            //{
            //    Console.WriteLine(
            //        "Unroutable message: {ReplyText}, routingKey={RoutingKey}",
            //        args.ReplyText,
            //        args.RoutingKey);
                
            //};
        }
    }
}
