using APP.Application.IService;
using APP.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace APP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationsController(INotificationService service)
        {
            _service = service;
        }

        // Simulate record creation (replace with actual domain event later)
        [HttpPost("/api/orders")]
        public async Task<IActionResult> CreateOrder(CancellationToken ct)
        {
            var ev = new NewRecordCreated(
                Id: Guid.NewGuid().ToString("N"),
                Type: "order",
                UserId: "user-42", // replace with auth context later
                Timestamp: DateTimeOffset.UtcNow
            );

            await _service.NotifyNewRecordAsync(ev, ct);
            return Accepted(new { ev.Id });
        }

        [HttpGet("unread")]
        public async Task<IActionResult> GetUnread([FromQuery] string userId, CancellationToken ct)
        {
            var count = await _service.GetUnreadCountAsync(userId, ct);
            return Ok(new { userId, count });
        }

        [HttpPost("{id}/read")]
        public async Task<IActionResult> MarkRead(string id, [FromQuery] string userId, CancellationToken ct)
        {
            await _service.MarkReadAsync(userId, id, ct);
            return NoContent();
        }

        [HttpGet("recent")]
        public async Task<IActionResult> GetRecent([FromQuery] string userId, [FromQuery] int take, CancellationToken ct)
        {
            var items = await _service.GetRecentAsync(userId, take, ct);
            return Ok(items);
        }
    }
}
