
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.POC.Rabbit.Connection;
using RabbitMQ.POC.Rabbit.Model;
using System.Text.Json;

namespace RabbitMQ.POC.Rabbit.Suscriber.Implements
{
    public class RabbitMQSubscriber(IConnectionProvider connectionProvider) : IRabbitMQSubscriber
    {
        private IConnection _connection;
        private IChannel _channel;

        public async Task SubscribeAsync<TMessage>(Func<TMessage, Task<bool>> handler) where TMessage : class
        {
            _connection = await connectionProvider.GetConnection<IConnection>();
            _channel = await _connection.CreateChannelAsync();

            var exchange = Constants.EXCHANGE;
            var queue = Constants.EXCHANGE;
            await _channel.ExchangeDeclareAsync(exchange, "fanout", true, false);
            await _channel.QueueDeclareAsync(exchange, true, false, false);
            await _channel.QueueBindAsync(queue, exchange, string.Empty);
            await _channel.BasicQosAsync(0U, 1, false);

            AsyncEventingBasicConsumer consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var message = JsonSerializer.Deserialize<Message<TMessage>>((ReadOnlySpan<byte>)ea.Body.ToArray());

                if (await handler(message.Data))
                    await _channel.BasicAckAsync(ea.DeliveryTag, false);
                else
                    await _channel.BasicNackAsync(ea.DeliveryTag, false, true);
            };
            await _channel.BasicConsumeAsync(queue, false, consumer);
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
