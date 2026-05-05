using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderService.Application.Contracts;
using OrderService.Application.Events;
using OrderService.Application.Exception;
using OrderService.Application.Results;
using OrderService.Application.Services;
using OrderService.Domain.Entities;
using OrderService.Infrastructure.Persistence;

namespace OrderService.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly OrderDbContext _dbContext;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<OrderService> _logger;


    public OrderService(OrderDbContext dbContext, IEventPublisher eventPublisher, ILogger<OrderService> logger)
    {
        _dbContext = dbContext;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task<CreateOrderResult> CreateOrderAsync(
        CreateOrderRequest request,
        string idempotencyKey)
    {
        var existingOrderId = await _dbContext.IdempotencyKeys
            .Where(x => x.Key == idempotencyKey)
            .Select(x => x.OrderId)
            .FirstOrDefaultAsync();

        if (existingOrderId != Guid.Empty)
        {

            _logger.LogInformation(
                    "Duplicate create order request detected. Returning existing OrderId {OrderId}",
                    existingOrderId);

            return new CreateOrderResult
            {
                OrderId = existingOrderId,
                EventPublished = true 
            };

        }

        var order = new Order(
            request.CustomerEmail,
            request.ProductCode,
            request.Quantity);

        _dbContext.Orders.Add(order);
        _dbContext.IdempotencyKeys.Add(
            new IdempotencyKey(idempotencyKey, order.Id));

        await _dbContext.SaveChangesAsync();
        bool eventPublished = true;
        try
        {

            var evt = new OrderCreatedEvent
            {
                EventId = Guid.NewGuid(),
                OrderId = order.Id,
                Email = order.CustomerEmail,
                OccurredAt = DateTime.UtcNow                
            };

            await _eventPublisher.PublishAsync(evt);

            _logger.LogInformation(
                "OrderCreated event published for OrderId {OrderId}",
                order.Id);
        }
        catch (Exception ex)
        {
            eventPublished = false;
            _logger.LogError(
                ex,
                "Order created but failed to publish event for OrderId {OrderId}",
                order.Id);
        }

        return new CreateOrderResult
        {
            OrderId = order.Id,
            EventPublished = eventPublished
        };

    }

    public async Task<Order> GetByIdAsync(Guid id)
    {
        var order = await _dbContext.Orders.FindAsync(id);

        if (order == null)
        {
            throw new NotFoundException($"Order with id {id} not found");
        }

        return order;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        return await _dbContext.Orders
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }
}