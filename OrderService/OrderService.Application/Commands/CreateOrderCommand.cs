using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Application.Commands
{
    public record CreateOrderCommand
    (
        string CustomerEmail,
        string ProductCode,
        int Quantity,
        string IdempotencyKey
    );
}
