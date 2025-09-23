using APP.Application.IService;
using APP.Contracts.DTOs;
using APP.Contracts.Interface;
using APP.Infrastructure.Hub;
using Microsoft.AspNetCore.SignalR;

namespace APP.Infrastructure.Dispatchers
{
    // The SignalRNotificationDispatcher class is responsible for sending notifications to SignalR clients.
    // It uses the IHubContext to interact with the NotificationHub and trigger client-side events.
    public class SignalRNotificationDispatcher : INotificationDispatcher
    {
        private readonly IHubContext<NotificationHub, INotificationClient> _hubContext;

        // Constructor to initialize the SignalR hub context.
        // The hub context is used to send messages to connected clients.
        public SignalRNotificationDispatcher(IHubContext<NotificationHub, INotificationClient> hubContext)
        {
            _hubContext = hubContext;
        }

        // Sends a dashboard event to all connected clients.
        // This method is typically used for broadcasting general updates or notifications.
        public Task BroadcastDashboardAsync(DashboardEvent dashboardEvent, CancellationToken ct)
            => _hubContext.Clients.All.ReceiveDashboardEvent(dashboardEvent);

        // Updates the unread notification count for a specific user.
        // This method sends the unread count to clients in the group named after the user ID.
        public Task PublishUnreadCountAsync(string userId, int count, CancellationToken ct)
            => _hubContext.Clients.Group(userId).UpdateUnreadCount(userId, count);

        // Sends a direct notification to a specific user group.
        // This method is used to send personalized notifications to a specific user.
        public Task SentToUserAsync(string userId, NotificationMessage notificationMessage, CancellationToken cancellationToken)
            => _hubContext.Clients.Group(userId).ReceiveNotification(notificationMessage);
    }
}
