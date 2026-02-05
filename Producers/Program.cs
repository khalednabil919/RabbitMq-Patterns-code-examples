using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Configurations;
using System.Runtime.InteropServices;
using System.Text;

var confiruration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();


var rabbitmqConfig = confiruration.GetSection(nameof(RabbitMQConfiguration)).Get<RabbitMQConfiguration>();
var factory = new ConnectionFactory
{
    HostName = rabbitmqConfig.Server,
    UserName = rabbitmqConfig.Username,
    Password = rabbitmqConfig.Password,
};
using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

await channel.ExchangeDeclareAsync(exchange: rabbitmqConfig.ExchangeName,
    type: ExchangeType.Direct);

var message = "Hello from Producer!";
var body = Encoding.UTF8.GetBytes(message);
await channel.BasicPublishAsync(rabbitmqConfig.ExchangeName, "", false ,new BasicProperties() ,body);

Console.WriteLine($"Send message: {message}");

Console.ReadLine();