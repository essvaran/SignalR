// Notifications.WebApi/Program.cs
using APP.Application.IService;
using APP.Application.Service;
using APP.Infrastructure.Dispatchers;
using APP.Infrastructure.Hub;
using APP.Infrastructure.Stores;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); // add controllers

builder.Services.AddSignalR();
builder.Services.AddCors(o =>
{
    o.AddPolicy("WebApp", p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

// DI wiring
builder.Services.AddSingleton<INotificationStore, InMemoryNotificationStore>(); // swap with DB impl later
builder.Services.AddSingleton<INotificationDispatcher, SignalRNotificationDispatcher>();
builder.Services.AddScoped<INotificationService, NotificationService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("WebApp");
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers(); // map controller routes
app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
