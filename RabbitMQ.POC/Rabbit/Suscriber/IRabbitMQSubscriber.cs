namespace RabbitMQ.POC.Rabbit.Suscriber
{
    public interface IRabbitMQSubscriber : IAsyncDisposable
    {
        Task SubscribeAsync<TMessage>(Func<TMessage, Task<bool>> handler) where TMessage : class;
    }
}
