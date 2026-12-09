using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
var app = builder.Build();
app.MapHub<ChatHub>("hubs/chat");

app.Run();

public record ChatMessageDto(string Sender, string Text, DateTimeOffset SentAt);
public class ChatHub : Hub
{
    public async Task SendMessage(string sender, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }
        var sentat = DateTimeOffset.UtcNow;
        var message = new ChatMessageDto( sender, text.Trim(), sentat ) ;

        await Clients.All.SendAsync("RecieveMessage", message);
    
    }
}

public class HistoryStore
{
    private readonly object _lock = new();
    private readonly List<ChatMessageDto> _messages = new();
    private const int MaxMessages = 100;
    public void Add(ChatMessageDto message)
    {
        lock (_lock)
        {
            _messages.Add(message);
            if (_messages.Count > MaxMessages)
            {
                _messages.RemoveAt(0);
            }
        }   
    }
        public IReadOnlyList<ChatMessageDto> GetRecent()
        {
            lock (_lock)
            {
                return _messages.ToList();
            }
        }
    }

