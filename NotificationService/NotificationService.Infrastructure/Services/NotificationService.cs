using Microsoft.EntityFrameworkCore;
using NotificationService.Application.Exception;
using NotificationService.Application.Services;
using NotificationService.Domain.Entities;
using NotificationService.Infrastructure.Persistence;

namespace NotificationService.Infrastructure.Services
{
    public class NotificationService : Application.Services.INotificationService
    {
        private readonly NotificationDbContext _dbContext;

        public NotificationService(NotificationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Notification>> GetAllAsync(Guid? orderId)
        {
            IQueryable<Notification> query = _dbContext.Notifications.AsNoTracking();

            if (orderId.HasValue)
            {
                query = query.Where(n => n.OrderId == orderId.Value);
            }

            return await query.OrderByDescending(n => n.CreatedAt).ToListAsync();
        }

        public async Task<Notification> GetByIdAsync(Guid id)
        {
            var notification = await _dbContext.Notifications.FindAsync(id);

            if (notification == null)
            {
                throw new NotFoundException($"Notification with id {id} not found.");
            }

            return notification;
        }
    }
}