using System.ComponentModel.DataAnnotations;

namespace OrderService.API.Contracts
{
    public class CreateOrderRequest
    {
        [Required, EmailAddress]
        public string CustomerEmail { get; set; } = default!;

        [Required]
        public string ProductCode { get; set; } = default!;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}