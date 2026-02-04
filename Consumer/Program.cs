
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
await channel.QueueDeclareAsync(queue: rabbitmqConfig.QueueName, durable: false, exclusive: false, autoDelete: false, arguments: null);
var consumer = new AsyncEventingBasicConsumer(channel);
await channel.BasicQosAsync(0, 1,global:false);
var random = new Random();

consumer.ReceivedAsync += async (sender, args) =>
{
    var processingTime = random.Next(1, 6);
    var body = args.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"Message Received: {message} " +
        $"will take {processingTime} secs to process");
    Thread.Sleep(TimeSpan.FromSeconds(processingTime));
    await channel.BasicAckAsync(args.DeliveryTag, false);
    await Task.CompletedTask;

};
await channel.BasicConsumeAsync(queue: rabbitmqConfig.QueueName, autoAck: false, consumer: consumer);
Console.ReadLine();