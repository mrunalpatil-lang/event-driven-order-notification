using Microsoft.AspNetCore.Mvc;
using OrderService.API.Models;
using OrderService.Application.Contracts;
using OrderService.Application.Events;
using OrderService.Application.Results;
using OrderService.Application.Services;
using OrderService.Domain.Entities;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IEventPublisher _publisher;
    public OrdersController(IOrderService orderService, IEventPublisher publisher)
    {
        _orderService = orderService;
        _publisher = publisher; 
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                    "Idempotency-Key header is required"));
        }

        var result = await _orderService.CreateOrderAsync(request, idempotencyKey);

        return Ok(
            ApiResponse<CreateOrderResult>.Ok(
                result,
                "Order created successfully"));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await _orderService.GetByIdAsync(id);

        return Ok(
            ApiResponse<Order>.Ok(order));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _orderService.GetAllAsync();

        return Ok(
            ApiResponse<IEnumerable<Order>>.Ok(orders));
    }
}