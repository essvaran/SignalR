using APP.Contracts.DTOs;

namespace APP.Contracts.Interface
{
    public interface INotificationClient
    {
        Task ReceiveNotification(NotificationMessage message);
        Task UpdateUnreadCount(string userId, int unreadCount);
        Task ReceiveDashboardEvent(DashboardEvent dashboardEvent);
    }
}
