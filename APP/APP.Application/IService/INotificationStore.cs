using APP.Contracts.DTOs;

namespace APP.Application.IService
{
    public interface INotificationStore
    {
        Task AddAsync(NotificationMessage notificationMessage, CancellationToken cancellationToken);
        Task MarkReadAsync(string userId,  string notificationId, CancellationToken cancellationToken);
        Task<int> GetUnreadCountAsync(string userId,  CancellationToken cancellationToken);
        Task<IReadOnlyList<NotificationMessage>> GetRecentAsync(string userId, int take, CancellationToken cancellationToken);
    }
}
