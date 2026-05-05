namespace NotificationService.Application.Events
{
    public class OrderCreatedEvent
    {
        public Guid EventId { get; set; }
        public Guid OrderId { get; set; }
        public string Email { get; set; } = default!;
        public string Type { get; set; } = "ORDER_CREATED";
        public DateTime OccurredAt { get; set; }
    }
}