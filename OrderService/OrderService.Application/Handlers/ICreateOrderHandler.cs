using OrderService.Application.Commands;
using OrderService.Domain.Entities;

namespace OrderService.Application.Handlers
{
    public interface ICreateOrderHandler
    {
        Task<Order> HandleAsync(CreateOrderCommand command);
    }
}
