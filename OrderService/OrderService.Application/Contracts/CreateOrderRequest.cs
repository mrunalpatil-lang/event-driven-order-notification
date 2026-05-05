namespace OrderService.Application.Contracts
{
    public class CreateOrderRequest
    {       
        public string CustomerEmail { get; set; }

        public string ProductCode { get; set; }

        public int Quantity { get; set; }
    }
}