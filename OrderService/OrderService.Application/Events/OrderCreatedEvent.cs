namespace OrderService.Application.Events
{
    public class OrderCreatedEvent
    {
        public Guid EventId { get; init; }
        public Guid OrderId { get; init; }
        public string Email { get; init; } = default!;
        public string Type { get; init; } = "ORDER_CREATED";
        public bool Delivered { get; init; }
        public string? ErrorMessage { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
