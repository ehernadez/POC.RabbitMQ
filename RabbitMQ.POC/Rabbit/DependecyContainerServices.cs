using RabbitMQ.POC.Rabbit.Connection;
using RabbitMQ.POC.Rabbit.Options;
using RabbitMQ.POC.Rabbit.Publisher;
using RabbitMQ.POC.Rabbit.Publisher.Implements;
using RabbitMQ.POC.Rabbit.Suscriber;
using RabbitMQ.POC.Rabbit.Suscriber.Implements;

namespace RabbitMQ.POC.Rabbit
{
    public static class DependecyContainerServices
    {
        public static IServiceCollection AddBus(this IServiceCollection services)
        {
            services.AddOptions<RabbitConnectionOptions>().BindConfiguration("RabbitConnection");
            services.AddSingleton<IConnectionProvider, RabbitConnectionProvider>();
            return services;
        }

        public static IServiceCollection AddPublisher(this IServiceCollection services)
        {
            services.AddSingleton<IRabbitMQPublisher, RabbitMQPublisher>();
            return services;
        }

        public static IServiceCollection AddConsumer(this IServiceCollection services)
        {
            services.AddSingleton<IRabbitMQSubscriber, RabbitMQSubscriber>();
            return services;
        }
    }
}
