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

var replyQueue = (await channel.QueueDeclareAsync(queue: "", exclusive: true));

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (sender, args) =>
{
    var body = args.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"Second Consumer : Message Received: {message}");
    await Task.CompletedTask;

};
await channel.BasicConsumeAsync(queue: replyQueue.QueueName, autoAck: true, consumer: consumer);

var properites = new BasicProperties
{
    ReplyTo = replyQueue.QueueName,
    CorrelationId = Guid.NewGuid().ToString()
};
var message = "Hey Code Melters";
var body = Encoding.UTF8.GetBytes(message);
Console.WriteLine($"Client Sending Request: {message}\n{properites.CorrelationId}");
await channel.QueueDeclareAsync(queue: rabbitmqConfig.QueueName, exclusive: false);
await channel.BasicPublishAsync("", rabbitmqConfig.QueueName, true, properites, body);

Console.ReadLine();
