using RabbitMQ.Client;
using RabbitMQ.POC.Rabbit.Connection;
using RabbitMQ.POC.Rabbit.Model;
using System.Text.Json;

namespace RabbitMQ.POC.Rabbit.Publisher.Implements
{
    public class RabbitMQPublisher(IConnectionProvider connectionProvider) : IRabbitMQPublisher
    {
        private IConnection _connection;
        private IChannel _channel;

        public async Task PublishAsync<TMessage>(TMessage message, string? messageId = null, string? routingKey = null) where TMessage : class
        {
            _connection = await connectionProvider.GetConnection<IConnection>();
            _channel = await _connection.CreateChannelAsync();

            var exchange = Constants.EXCHANGE;
            await _channel.ExchangeDeclareAsync(exchange, "fanout", true, false);
            byte[] body = BuildMessage(message, messageId);

            await _channel.BasicPublishAsync(exchange, routingKey ?? "", (ReadOnlyMemory<byte>)body);
        }

        private byte[] BuildMessage<TMessage>(TMessage message, string? messageId) where TMessage : class
        {
            TMessage data = message;
            Guid guid;

            string messageId1 = messageId;
            if (messageId1 == null)
            {
                guid = Guid.NewGuid();
                messageId1 = guid.ToString();
            }

            return JsonSerializer.SerializeToUtf8Bytes(new Message<TMessage>(data, messageId1));
        }

        public async ValueTask DisposeAsync()
        {
            if (_channel != null)
            {
                await _channel.CloseAsync();
                await _channel.DisposeAsync();
            }
            if (_connection != null)
            {
                await _connection.CloseAsync();
                await _connection.DisposeAsync();
            }
        }
    }
}
