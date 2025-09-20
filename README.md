# SignalR Demo (.NET & Angular)

This repository demonstrates a real-time notification system using SignalR with .NET backend and Angular frontend. It also includes a .NET console app for testing SignalR functionality.

## What is SignalR?

SignalR is a library for ASP.NET that enables real-time web functionality, allowing server code to push updates to connected clients instantly. It abstracts the complexities of persistent connections and provides a simple API for broadcasting messages.

### Use Cases

- Real-time notifications (chat, alerts)
- Live dashboards
- Collaborative apps (whiteboards, games)
- Streaming data (stock prices, telemetry)

## Pros and Cons

**Pros:**

- Real-time communication with minimal effort
- Automatic fallback to best transport (WebSockets, Server-Sent Events, Long Polling)
- Scalable with Azure SignalR Service
- Supports multiple platforms (.NET, JavaScript, Java, etc.)

**Cons:**

- Requires persistent connections (may not work in all network environments)
- Can add complexity to scaling and deployment
- Not suitable for all use cases (e.g., simple REST APIs)

## Example & Syntax

**Server (Hub):**

```csharp
public class NotificationHub : Hub
{
	public async Task SendMessage(string user, string message)
	{
		await Clients.All.SendAsync("ReceiveMessage", user, message);
	}
}
```

**Client (JavaScript):**

```js
const connection = new signalR.HubConnectionBuilder()
  .withUrl("/notificationHub")
  .build();

connection.on("ReceiveMessage", (user, message) => {
  console.log(user + ": " + message);
});

connection.start();
```

## Project Structure & SignalR Flow

```
APP/
├── APP.API/           # .NET Web API (SignalR Hub, Controllers)
├── APP.Application/   # Application logic (NotificationService)
├── APP.Contracts/     # Shared DTOs, interfaces (NotificationMessage, DashboardEvent)
├── APP.Domain/        # Domain models (NewRecordCreated)
├── APP.Infrastructure/# Infrastructure (SignalR dispatcher, Hub)
├── APP.UI/            # Angular frontend (optional)
├── TestSignalR/       # .NET Console app (SignalR client for testing)
```

### How SignalR Works in This Project

1. **Backend (APP.API):**
   - Defines a `NotificationHub` for SignalR communication.
   - Controllers (e.g., `NotificationController`) trigger notifications/events.
2. **Application Layer:**
   - `NotificationService` creates and dispatches notifications.
   - Uses `INotificationDispatcher` to send messages via SignalR.
3. **Infrastructure Layer:**
   - `SignalRNotificationDispatcher` sends messages to groups or broadcasts to all clients.
   - Groups are used for user-specific notifications; broadcasts for general events.
4. **Client (TestSignalR Console App):**
   - Connects to the SignalR hub.
   - Listens for events: direct notifications, dashboard broadcasts, unread count updates.
   - Displays received events in the console for easy testing.

### Console App for Testing

- Instead of a browser or Angular client, a .NET console app is used to verify SignalR events.
- The app connects to the hub, joins the correct group, and prints all received notifications and events.
- This is useful for backend/integration testing and development.

## How to Run

1. Start the backend API (`APP.API`).
2. Run the console app (`TestSignalR`).
3. Trigger events via API endpoints (e.g., create order).
4. Observe real-time notifications/events in the console.

## Further Reading

- [Microsoft Docs: SignalR](https://learn.microsoft.com/en-us/aspnet/core/signalr/introduction)
- [SignalR for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/signalr)

---

Feel free to explore the code and experiment with real-time features!
