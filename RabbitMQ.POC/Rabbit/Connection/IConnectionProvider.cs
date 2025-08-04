namespace RabbitMQ.POC.Rabbit.Connection
{
    public interface IConnectionProvider
    {
        Task<T> GetConnection<T>() where T : class;
    }
}
