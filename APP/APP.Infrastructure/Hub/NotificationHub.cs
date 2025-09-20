

using APP.Contracts.Interface;
using Microsoft.AspNetCore.SignalR;

namespace APP.Infrastructure.Hub
{
    public class NotificationHub : Hub<INotificationClient>
    {
        public override async Task OnConnectedAsync()
        {
            // Use UserIdentifier so multiple tabs/devices map to same logical user
            var userId = Context.UserIdentifier ?? Context.ConnectionId;
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
            // Add all connections to 'user-42' group for testing
            await Groups.AddToGroupAsync(Context.ConnectionId, "user-42");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier ?? Context.ConnectionId;
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
            await base.OnDisconnectedAsync(exception);
        }
    }
}
