using APP.Contracts.Interface;
using Microsoft.AspNetCore.SignalR;

namespace APP.Infrastructure.Hub
{
    // The NotificationHub class is a SignalR hub that facilitates real-time communication between the server and clients.
    // Clients connect to this hub to send and receive notifications, join groups, and manage their connections.
    public class NotificationHub : Hub<INotificationClient>
    {
        // This method is triggered when a client connects to the hub.
        // It adds the client to a SignalR group based on their user identifier or connection ID.
        // Groups are used to send targeted messages to specific users or groups of users.
        public override async Task OnConnectedAsync()
        {
            // Retrieve the user identifier; if not available, use the connection ID as a fallback.
            var userId = Context.UserIdentifier ?? Context.ConnectionId;

            // Add the client to a group named after their user identifier.
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);

            // For testing purposes, add all clients to a common group named "user-42".
            // This allows testing group-based messaging without requiring authentication.
            await Groups.AddToGroupAsync(Context.ConnectionId, "user-42");

            // Call the base implementation to ensure proper SignalR lifecycle handling.
            await base.OnConnectedAsync();
        }

        // This method is triggered when a client disconnects from the hub.
        // It removes the client from the SignalR group they were previously added to.
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Retrieve the user identifier; if not available, use the connection ID as a fallback.
            var userId = Context.UserIdentifier ?? Context.ConnectionId;

            // Remove the client from the group named after their user identifier.
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);

            // Call the base implementation to ensure proper SignalR lifecycle handling.
            await base.OnDisconnectedAsync(exception);
        }
    }
}
