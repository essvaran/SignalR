    using APP.Contracts.DTOs;

    namespace APP.Application.IService
    {
        public interface INotificationDispatcher
        {
            Task SentToUserAsync(string userId, NotificationMessage notificationMessage, CancellationToken cancellationToken);
            Task BroadcastDashboardAsync(DashboardEvent dashboardEvent, CancellationToken cancellationToken);
            Task PublishUnreadCountAsync(string userId, int count, CancellationToken cancellationToken);
        }
    }
