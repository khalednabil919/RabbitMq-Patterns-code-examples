namespace Producer.Services
{
    public interface IRabbitMQService
    {
        public Task Publish<T>(T message, string bindingKey);
    }
}
