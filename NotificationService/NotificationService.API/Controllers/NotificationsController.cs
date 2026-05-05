using Microsoft.AspNetCore.Mvc;
using NotificationService.API.Models;
using NotificationService.Application.Contracts;
using NotificationService.Application.Services;
using NotificationService.Domain.Entities;

namespace NotificationService.API.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetNotificationsRequest request)
        {
            var notifications = await _notificationService.GetAllAsync(request.OrderId);

            return Ok(ApiResponse<IEnumerable<Notification>>.Ok(notifications, "Notifications retrieved successfully"));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var notification = await _notificationService.GetByIdAsync(id);

            return Ok(ApiResponse<Notification>.Ok(notification));
        }
    }
}