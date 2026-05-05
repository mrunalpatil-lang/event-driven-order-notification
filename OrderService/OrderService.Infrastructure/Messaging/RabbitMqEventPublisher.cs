using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OrderService.Application.Events;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace OrderService.Infrastructure.Messaging
{
    public class RabbitMqEventPublisher : IEventPublisher
    {
        private readonly string _host;
        private readonly string _exchange;
        private readonly ILogger<RabbitMqEventPublisher> _logger;

        public RabbitMqEventPublisher(IConfiguration configuration, ILogger<RabbitMqEventPublisher> logger)
        {
            _host = configuration["RabbitMq:Host"]!;
            _exchange = configuration["RabbitMq:Exchange"]!;
            _logger = logger;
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


            _logger.LogInformation(
                       "Published event {EventType} to RabbitMQ",
                       typeof(T).Name);

            return Task.CompletedTask;
        }
    }
}