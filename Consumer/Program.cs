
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

await channel.ExchangeDeclareAsync(exchange: rabbitmqConfig.SecondExchangeName, type: ExchangeType.Fanout);


await channel.QueueDeclareAsync(queue: rabbitmqConfig.QueueName);
await channel.QueueBindAsync(queue: rabbitmqConfig.QueueName, exchange: rabbitmqConfig.SecondExchangeName, routingKey:"");

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync +=  (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"Received new message: {message}");
    return Task.CompletedTask;
};
await channel.BasicConsumeAsync(queue: rabbitmqConfig.QueueName, autoAck: false, consumer: consumer);

Console.WriteLine("Consuming");
Console.ReadLine();