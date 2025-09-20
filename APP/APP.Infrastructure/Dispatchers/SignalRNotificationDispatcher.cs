using APP.Application.IService;
using APP.Contracts.DTOs;
using APP.Contracts.Interface;
using APP.Infrastructure.Hub;
using Microsoft.AspNetCore.SignalR;

namespace APP.Infrastructure.Dispatchers
{
    public class SignalRNotificationDispatcher : INotificationDispatcher
    {

        private readonly IHubContext<NotificationHub, INotificationClient> _hubContext;

        public SignalRNotificationDispatcher(IHubContext<NotificationHub, INotificationClient> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task BroadcastDashboardAsync(DashboardEvent dashboardEvent, CancellationToken ct)
            => _hubContext.Clients.All.ReceiveDashboardEvent(dashboardEvent);

        public Task PublishUnreadCountAsync(string userId, int count, CancellationToken ct)
            => _hubContext.Clients.Group(userId).UpdateUnreadCount(userId, count);

        public Task SentToUserAsync(string userId, NotificationMessage notificationMessage, CancellationToken cancellationToken) => _hubContext.Clients.Group(userId).ReceiveNotification(notificationMessage);
    }
}
