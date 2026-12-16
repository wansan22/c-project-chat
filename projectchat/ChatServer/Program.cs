using Microsoft.AspNetCore.SignalR;
using ChatShared;
using ChatServer;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

SqliteMessageStore messageStore = new SqliteMessageStore("Data Source=chat.db");

try
{
    await messageStore.InitializeAsync();
}
catch (Exception ex)
{
    Console.WriteLine($"Не удалось инициализировать БД: {ex.Message}");
    return;
}

builder.Services.AddSignalR();
builder.Services.AddSingleton<IMessageStore>(messageStore);

WebApplication app = builder.Build();

app.MapHub<ChatHub>("hubs/chat");

app.Run();

