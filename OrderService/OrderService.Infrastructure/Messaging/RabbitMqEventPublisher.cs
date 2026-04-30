using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using OrderService.Application.Events;

namespace OrderService.Infrastructure.Messaging
{
    public class RabbitMqEventPublisher : IEventPublisher
    {
        private readonly string _host;
        private readonly string _exchange;

        public RabbitMqEventPublisher(IConfiguration configuration)
        {
            _host = configuration["RabbitMq:Host"]!;
            _exchange = configuration["RabbitMq:Exchange"]!;
        }

        public Task PublishAsync<T>(T @event) where T : class
        {
            var factory = new ConnectionFactory { HostName = _host };
            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.ExchangeDeclare(
                exchange: _exchange,
                type: ExchangeType.Fanout,
                durable: true);

            var body = Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(@event));

            channel.BasicPublish(
                exchange: _exchange,
                routingKey: string.Empty,
                basicProperties: null,
                body: body);

            return Task.CompletedTask;
        }
    }
}