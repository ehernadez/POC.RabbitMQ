using RabbitMQ.POC.Rabbit.Suscriber;

namespace RabbitMQ.POC.Rabbit
{
    public class WorkerConsumer : BackgroundService
    {
        private readonly IRabbitMQSubscriber _rabbitMQSubscriber;

        public WorkerConsumer(IRabbitMQSubscriber rabbitMQSubscriber)
        {
            _rabbitMQSubscriber = rabbitMQSubscriber;
        }

        protected async Task<bool> Consume(object message)
        {
            Console.WriteLine("Message received: " + message.ToString());
            // Implementa aquí el procesamiento del mensaje
            return await Task.FromResult(true);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await _rabbitMQSubscriber.SubscribeAsync<object>(Consume);
        }
    }
}
