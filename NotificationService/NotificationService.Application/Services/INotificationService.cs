using NotificationService.Domain.Entities;

namespace NotificationService.Application.Services
{
    public interface INotificationService
    {
        Task<IEnumerable<Notification>> GetAllAsync(Guid? orderId);
        Task<Notification> GetByIdAsync(Guid id);
    }
}