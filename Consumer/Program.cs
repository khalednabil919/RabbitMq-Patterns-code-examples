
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

await channel.ExchangeDeclareAsync(exchange: rabbitmqConfig.ExchangeName, type: ExchangeType.Direct);
await channel.ExchangeDeclareAsync(exchange: rabbitmqConfig.DLExchangeName, type: ExchangeType.Fanout);

var arguments = new Dictionary<string, object>
{
    { "x-dead-letter-exchange", rabbitmqConfig.DLExchangeName },
    { "x-message-ttl", 1000}
};

await channel.QueueDeclareAsync(queue: rabbitmqConfig.QueueName, arguments:arguments);
await channel.QueueBindAsync(queue: rabbitmqConfig.QueueName, exchange: rabbitmqConfig.ExchangeName, routingKey:"");

var mainConsumer = new AsyncEventingBasicConsumer(channel);
mainConsumer.ReceivedAsync +=  (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"Main - Received new message: {message}");
    return Task.CompletedTask;
};

await channel.QueueDeclareAsync(queue: rabbitmqConfig.DLXQueueName);
await channel.QueueBindAsync(queue: rabbitmqConfig.DLXQueueName, exchange: rabbitmqConfig.DLExchangeName, routingKey: "");


var dlxConsumer = new AsyncEventingBasicConsumer(channel);
dlxConsumer.ReceivedAsync += (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"Main - Received new message: {message}");
    return Task.CompletedTask;
};

await channel.BasicConsumeAsync(queue: rabbitmqConfig.DLXQueueName, consumer: dlxConsumer);

Console.ReadLine();