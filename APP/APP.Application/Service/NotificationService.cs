using APP.Application.IService;
using APP.Contracts.DTOs;
using APP.Contracts.ENUMs;
using APP.Domain.Models;

namespace APP.Application.Service
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationDispatcher _dispatcher;
        private readonly INotificationStore _notificationStore;

        public NotificationService(INotificationStore notificationStore, INotificationDispatcher notificationDispatcher)
        {
            _dispatcher = notificationDispatcher;
            _notificationStore = notificationStore;
        }

        public Task<IReadOnlyList<NotificationMessage>> GetRecentAsync(string userId, int take, CancellationToken ct) => _notificationStore.GetRecentAsync(userId, take, ct);

        public Task<int> GetUnreadCountAsync(string userId, CancellationToken ct) => _notificationStore.GetUnreadCountAsync(userId, ct);

        public async Task MarkReadAsync(string userId, string notificationId, CancellationToken ct)
        {
            await _notificationStore.MarkReadAsync(userId, notificationId, ct);
            var unread =await _notificationStore.GetUnreadCountAsync(userId, ct);
            await _dispatcher.PublishUnreadCountAsync(userId, unread, ct);
        }

        public async Task NotifyNewRecordAsync(NewRecordCreated ev, CancellationToken ct)
        {
        var message = new NotificationMessage(
            Id: Guid.NewGuid().ToString("N"),
            UserId: ev.UserId ?? "broadcast",
            Title: $"{ev.Type} created",
            Body: $"A new {ev.Type} with Id {ev.Id} was created.",
            Severity: NotificationSeverity.Info,
            Timestamp: ev.Timestamp,
            IsRead: false
        );

        // Persist only if targeted to a user (for unread counts)
        if (!string.Equals(message.UserId, "broadcast", StringComparison.OrdinalIgnoreCase))
        {
            await _notificationStore.AddAsync(message, ct);
            var unread = await _notificationStore.GetUnreadCountAsync(message.UserId, ct);
            await _dispatcher.PublishUnreadCountAsync(message.UserId, unread, ct);
            await _dispatcher.SentToUserAsync(message.UserId, message, ct);
        }
        else
        {
            // Dashboard broadcast for general feed
            var evt = new DashboardEvent(
                Id: message.Id,
                Topic: ev.Type,
                Summary: message.Title,
                Timestamp: message.Timestamp,
                Payload: new { ev.Id, ev.Type }
            );
            await _dispatcher.BroadcastDashboardAsync(evt, ct);
        }
    }
    }
}
