using Microsoft.EntityFrameworkCore;
using OrderService.Application.Commands;
using OrderService.Application.Events;
using OrderService.Application.Handlers;
using OrderService.Domain.Entities;
using OrderService.Infrastructure.Persistence;

namespace OrderService.Infrastructure
{
    public class CreateOrderHandler : ICreateOrderHandler
    {
        private readonly OrderDbContext _dbContext;
        private readonly IEventPublisher _eventPublisher;

        public CreateOrderHandler(
            OrderDbContext dbContext,
            IEventPublisher eventPublisher)
        {
            _dbContext = dbContext;
            _eventPublisher = eventPublisher;
        }

        public async Task<Order> HandleAsync(CreateOrderCommand command)
        {
            // Idempotency check
            var existingKey = await _dbContext.IdempotencyKeys
                .FirstOrDefaultAsync(x => x.Key == command.IdempotencyKey);

            if (existingKey != null)
            {
                return await _dbContext.Orders
                    .FirstAsync(o => o.Id == existingKey.OrderId);
            }

            // Create order
            var order = new Order(
                command.CustomerEmail,
                command.ProductCode,
                command.Quantity
            );

            _dbContext.Orders.Add(order);
            _dbContext.IdempotencyKeys.Add(
                new IdempotencyKey(command.IdempotencyKey, order.Id)
            );

            await _dbContext.SaveChangesAsync();

            var orderCreatedEvent = new OrderCreatedEvent
            {
                EventId = Guid.NewGuid(),
                OrderId = order.Id,
                Email = order.CustomerEmail,
                CreatedAt = DateTime.UtcNow,
                Delivered = false
            };

            await _eventPublisher.PublishAsync(orderCreatedEvent);

            return order;
        }
    }
}