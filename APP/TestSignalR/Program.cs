// ConsoleClient/Program.cs
using APP.Contracts.DTOs;
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("https://localhost:7026/hubs/notifications", options =>
    {
        options.HttpMessageHandlerFactory = handler =>
        {
            if (handler is HttpClientHandler clientHandler)
                clientHandler.ServerCertificateCustomValidationCallback +=
                    (sender, cert, chain, sslPolicyErrors) => true;
            return handler;
        };
    })
    .WithAutomaticReconnect()
    .Build();

connection.On<NotificationMessage>("ReceiveNotification", msg =>
{
    Console.WriteLine($"Direct notification: {msg.Title} - {msg.Body}");
});

connection.On<string, int>("UpdateUnreadCount", (userId, unreadCount) =>
{
    Console.WriteLine($"Unread count for {userId}: {unreadCount}");
});

connection.On<DashboardEvent>("ReceiveDashboardEvent", evt =>
{
    Console.WriteLine($"Dashboard event: {evt.Summary} (Topic: {evt.Topic})");
});
await connection.StartAsync();
Console.WriteLine("Connected to SignalR Hub");


Console.ReadLine();
