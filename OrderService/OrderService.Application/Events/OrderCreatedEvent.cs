namespace OrderService.Application.Events
{
    public class OrderCreatedEvent
    {
        public Guid EventId { get; init; }
        public Guid OrderId { get; init; }
        public string Email { get; init; } = default!;
        public string Type { get; init; } = "ORDER_CREATED";
        public DateTime OccurredAt { get; init; }
    }
}
