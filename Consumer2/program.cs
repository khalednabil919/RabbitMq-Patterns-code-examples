using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Configurations;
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

var queueName = (await channel.QueueDeclareAsync()).QueueName;
await channel.QueueBindAsync(queue: queueName, exchange: rabbitmqConfig.ExchangeName, routingKey: rabbitmqConfig.BindingKey, arguments: null);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (sender, args) =>
{
    var body = args.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"Second Consumer : Message Received: {message}");
    await Task.CompletedTask;

};
await channel.BasicConsumeAsync(queue: queueName, autoAck: true, consumer: consumer);
Console.ReadLine();