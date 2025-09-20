using APP.Contracts.DTOs;
using APP.Domain.Models;

namespace APP.Application.IService
{
    public interface INotificationService
    {
        Task NotifyNewRecordAsync(NewRecordCreated ev, CancellationToken ct);
        Task<int> GetUnreadCountAsync(string userId, CancellationToken ct);
        Task<IReadOnlyList<NotificationMessage>> GetRecentAsync(string userId, int take, CancellationToken ct);
        Task MarkReadAsync(string userId, string notificationId, CancellationToken ct);
    }
}
