using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using NotificationService.Application.Events;
using NotificationService.Domain.Entities;
using NotificationService.Infrastructure.Persistence;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace NotificationService.Infrastructure.Messaging
{
    public class OrderCreatedConsumer : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OrderCreatedConsumer> _logger;

        private IConnection? _connection;
        private IModel? _channel;

        public OrderCreatedConsumer(
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration,
            ILogger<OrderCreatedConsumer> logger)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(3000, stoppingToken);

            var host = _configuration["RabbitMq:Host"];
            var exchange = "order.events";

            if (string.IsNullOrWhiteSpace(host))
            {
                throw new InvalidOperationException(
                    "RabbitMq:Host is not configured.");
            }

            var factory = new ConnectionFactory
            {
                HostName = host,
                DispatchConsumersAsync = true
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(
                exchange: exchange,
                type: ExchangeType.Fanout,
                durable: true);

            var queueName = "notification.order_created.queue";
            _channel.QueueDeclare(
                        queue: queueName,
                        durable: true,          // Survives server restarts
                        exclusive: false,       // Doesn't lock to one connection
                        autoDelete: false,      // Does NOT delete when service stops
                        arguments: null);
            _channel.QueueBind(queueName, exchange, "");

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.Received += async (_, ea) =>
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();

                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(json);

                if (orderEvent == null)
                {
                    _logger.LogWarning("Received null OrderCreatedEvent.");
                    return;
                }

                if (await dbContext.Notifications.AnyAsync(n => n.EventId == orderEvent.EventId))
                {
                    _logger.LogInformation(
                        "Duplicate event ignored. EventId {EventId}",
                        orderEvent.EventId);
                    return;
                }

                var notification = new Notification
                {
                    Id = Guid.NewGuid(),
                    EventId = orderEvent.EventId,
                    OrderId = orderEvent.OrderId,
                    CustomerEmail = orderEvent.Email,
                    Type = orderEvent.Type,
                    Delivered = true,
                    ErrorMessage = "Email sent (simulated)",
                    CreatedAt = DateTime.UtcNow,
                    OccurredAt = orderEvent.OccurredAt
                };

                dbContext.Notifications.Add(notification);
                await dbContext.SaveChangesAsync();

                _logger.LogInformation(
                    "Email delivered successfully to {Email} for OrderId {OrderId}",
                    orderEvent.Email,
                    orderEvent.OrderId);
            };

            _channel.BasicConsume(
                queue: queueName,
                autoAck: true,
                consumer: consumer);

            _logger.LogInformation("OrderCreatedConsumer is running.");

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            base.Dispose();
        }
    }
}