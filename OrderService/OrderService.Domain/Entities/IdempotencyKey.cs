using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Entities
{
    public class IdempotencyKey
    {
        public Guid Id { get; private set; }
        public string Key { get; private set; }
        public Guid OrderId { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private IdempotencyKey() { }

        public IdempotencyKey(string key, Guid orderId)
        {
            Id = Guid.NewGuid();
            Key = key;
            OrderId = orderId;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
