using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.POC.Rabbit.Options;

namespace RabbitMQ.POC.Rabbit.Connection
{
    public class RabbitConnectionProvider(IOptions<RabbitConnectionOptions> options) : IConnectionProvider
    {
        public async Task<T> GetConnection<T>() where T : class
        {
            IConnection connection = await CreateConnectionAsync();

            if (connection == null)
                throw new InvalidOperationException("RabbitMQ connection is not available");
            return connection is T obj ? obj : throw new InvalidOperationException("RabbitMQ connection is not available");
        }

        private async Task<IConnection> CreateConnectionAsync()
        {
            return await new ConnectionFactory()
            {
                HostName = options.Value.HostName,
                VirtualHost = options.Value.VirtualHost,
                UserName = options.Value.UserName,
                Password = options.Value.Password,
                Port = options.Value.Port
            }.CreateConnectionAsync();
        }
    }
}
