using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public string CustomerEmail { get; private set; }
        public string ProductCode { get; private set; }
        public int Quantity { get; private set; }
        public string Status { get; private set; } = "Created";
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        private Order() { }

        public Order(string customerEmail, string productCode, int quantity)
        {
            Id = Guid.NewGuid();
            CustomerEmail = customerEmail;
            ProductCode = productCode;
            Quantity = quantity;
            Status = "Created";
            CreatedAt = DateTime.UtcNow;

        }
    }
}
