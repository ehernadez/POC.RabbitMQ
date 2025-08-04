namespace RabbitMQ.POC.Rabbit.Publisher
{
    public interface IRabbitMQPublisher : IAsyncDisposable
    {
        Task PublishAsync<TMessage>(TMessage message, string? messageId = null, string? routingKey = null) where TMessage : class;
    }
}
