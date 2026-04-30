using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotificationService.Infrastructure.Persistence;
using NotificationService.Domain.Entities;

namespace NotificationService.API.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly NotificationDbContext _dbContext;

        public NotificationsController(NotificationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
         
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid? orderId)
        {
            IQueryable<Notification> query = _dbContext.Notifications;

            if (orderId.HasValue)
            {
                query = query.Where(n => n.OrderId == orderId.Value);
            }

            var notifications = await query
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return Ok(notifications);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var notification = await _dbContext.Notifications.FindAsync(id);

            if (notification == null)
            {
                return NotFound();
            }

            return Ok(notification);
        }
    }
}