
namespace OrderService.Application.Results
{
    public class CreateOrderResult
    {
        public Guid OrderId { get; set; }
        public bool EventPublished { get; set; }
    }
}
