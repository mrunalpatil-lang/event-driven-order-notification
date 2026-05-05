
using OrderService.Application.Contracts;
using OrderService.Application.Results;
using OrderService.Domain.Entities;

namespace OrderService.Application.Services;
public interface IOrderService
{
    Task<CreateOrderResult> CreateOrderAsync(CreateOrderRequest request, string idempotencyKey);
    Task<Order> GetByIdAsync(Guid id);
    Task<IEnumerable<Order>> GetAllAsync();
}
