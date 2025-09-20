using APP.Application.IService;
using APP.Contracts.DTOs;
using System.Collections.Concurrent;

namespace APP.Infrastructure.Stores
{
    public class InMemoryNotificationStore : INotificationStore
    {
        private readonly ConcurrentDictionary<string, List<NotificationMessage>> _store = new();

        public Task AddAsync(NotificationMessage message, CancellationToken ct)
        {
            var list = _store.GetOrAdd(message.UserId, _ => new List<NotificationMessage>());
            list.Add(message);
            return Task.CompletedTask;
        }

        public Task MarkReadAsync(string userId, string notificationId, CancellationToken ct)
        {
            if (_store.TryGetValue(userId, out var list))
            {
                var idx = list.FindIndex(n => n.Id == notificationId);
                if (idx >= 0)
                    list[idx] = list[idx] with { IsRead = true };
            }
            return Task.CompletedTask;
        }

        public Task<int> GetUnreadCountAsync(string userId, CancellationToken ct)
        {
            var count = _store.TryGetValue(userId, out var list)
                ? list.Count(n => !n.IsRead)
                : 0;
            return Task.FromResult(count);
        }

        public Task<IReadOnlyList<NotificationMessage>> GetRecentAsync(string userId, int take, CancellationToken ct)
        {
            var items = _store.TryGetValue(userId, out var list)
                ? list.OrderByDescending(n => n.Timestamp).Take(take).ToList()
                : new List<NotificationMessage>();
            return Task.FromResult((IReadOnlyList<NotificationMessage>)items);
        }
    }
}
