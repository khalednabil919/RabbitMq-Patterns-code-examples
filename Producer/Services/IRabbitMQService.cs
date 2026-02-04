using Shared.Messages;

namespace Producer.Services
{
    public interface IRabbitMQService
    {
        public Task Publish(CompetingConsumerMessage message);
    }
}
