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

## SignalR Packages and Setup

To use SignalR in your project, you need to install the following NuGet packages:

1. **Microsoft.AspNetCore.SignalR**: Provides the SignalR server-side library.

   ```bash
   dotnet add package Microsoft.AspNetCore.SignalR
   ```

2. **Microsoft.AspNetCore.SignalR.Client**: Provides the SignalR client-side library for .NET applications.

   ```bash
   dotnet add package Microsoft.AspNetCore.SignalR.Client
   ```

3. **Swashbuckle.AspNetCore** (optional): Adds Swagger support for API documentation.
   ```bash
   dotnet add package Swashbuckle.AspNetCore
   ```

## Methods Used in SignalR Implementation

### 1. **NotificationHub**

- **Purpose:** Acts as the SignalR hub for managing real-time communication.
- **Methods:**
  - `OnConnectedAsync`: Adds the client to a SignalR group based on their user identifier.
  - `OnDisconnectedAsync`: Removes the client from the SignalR group when disconnected.

### 2. **SignalRNotificationDispatcher**

- **Purpose:** Handles the actual dispatching of messages to SignalR clients.
- **Methods:**
  - `BroadcastDashboardAsync`: Sends dashboard events to all connected clients.
  - `PublishUnreadCountAsync`: Updates the unread notification count for a specific user.
  - `SentToUserAsync`: Sends a direct notification to a specific user group.

### 3. **NotificationService**

- **Purpose:** Contains the business logic for creating and dispatching notifications.
- **Methods:**
  - `NotifyNewRecordAsync`: Creates a new notification and dispatches it to the appropriate clients.
  - `MarkReadAsync`: Marks a notification as read and updates the unread count.

### 4. **Console Client (TestSignalR)**

- **Purpose:** A .NET console app used to test SignalR functionality.
- **Methods:**
  - `connection.On<NotificationMessage>`: Listens for direct notifications.
  - `connection.On<DashboardEvent>`: Listens for dashboard events.
  - `connection.On<int, string>`: Listens for unread count updates.

### How Custom Methods Trigger Signals

The `SignalRNotificationDispatcher` class contains custom methods that encapsulate the logic for sending messages to SignalR clients. These methods use the `IHubContext` to interact with the SignalR hub (`NotificationHub`) and trigger client-side events.

#### Methods and Their Functionality

1. **BroadcastDashboardAsync**

   - Sends a dashboard event to all connected clients.
   - Uses `_hubContext.Clients.All.ReceiveDashboardEvent(dashboardEvent)` to invoke the `ReceiveDashboardEvent` method on all clients.

2. **PublishUnreadCountAsync**

   - Updates the unread notification count for a specific user.
   - Uses `_hubContext.Clients.Group(userId).UpdateUnreadCount(userId, count)` to invoke the `UpdateUnreadCount` method on clients in the specified group.

3. **SentToUserAsync**
   - Sends a direct notification to a specific user group.
   - Uses `_hubContext.Clients.Group(userId).ReceiveNotification(notificationMessage)` to invoke the `ReceiveNotification` method on clients in the specified group.

#### How It Works

- **Server-Side:**

  - The `NotificationService` calls these methods to send messages to clients.
  - For example, `SentToUserAsync` is called with a `userId` and a `NotificationMessage`.

- **Dispatcher:**

  - The dispatcher methods use the `IHubContext` to send messages to SignalR clients.
  - The `Clients.Group`, `Clients.All`, or `Clients.User` methods determine which clients receive the message.

- **Client-Side:**
  - SignalR clients listen for the corresponding events (e.g., `ReceiveNotification`, `ReceiveDashboardEvent`) and execute the associated handlers.

This design abstracts the SignalR communication logic, making it reusable and easier to maintain.

---

Feel free to explore the code and experiment with real-time features!
