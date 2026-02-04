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



await channel.QueueDeclareAsync(queue: rabbitmqConfig.QueueName, exclusive: false);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (sender, args) =>
{
    var body = args.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"Server Recevied Request: {message}\n{args.BasicProperties.CorrelationId}");
    var replyMessage = $"Reply: Hope you are enjoiyng this playlist\n{args.BasicProperties.CorrelationId}";
    var replyBody = Encoding.UTF8.GetBytes(replyMessage);

    var properites = new BasicProperties
    {
    };
    await channel.BasicPublishAsync("", args.BasicProperties.ReplyTo!, true, properites, replyBody);
    await Task.CompletedTask;
};
await channel.BasicConsumeAsync(queue: rabbitmqConfig.QueueName, autoAck: true, consumer: consumer);
Console.ReadLine();