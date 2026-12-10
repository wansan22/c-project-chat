using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Services.AddSingleton<HistoryStore>();
var app = builder.Build();
app.MapHub<ChatHub>("hubs/chat");

app.Run();

public record ChatMessageDto(string Sender, string Text, DateTimeOffset SentAt);
public class ChatHub : Hub
{
    private readonly HistoryStore _history;
    public ChatHub(HistoryStore history)
    {
        _history = history;
    }
    public override async Task OnConnectedAsync()
    {
        var history = _history.GetRecent();
        await Clients.Caller.SendAsync("ReceiveHistory", history);
        await base.OnConnectedAsync(); 
    }
    public async Task SendMessage(string sender, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        var sentat = DateTimeOffset.UtcNow;
        var cleansender = sender.Trim();
        if (string.IsNullOrWhiteSpace(cleansender))
        {
            return;
        }
        var message = new ChatMessageDto( cleansender, text.Trim(), sentat ) ;

        _history.Add(message);
        await Clients.All.SendAsync("ReceiveMessage", message);
    
    }
}

public class HistoryStore
{
    private readonly object _lock = new();
    private readonly List<ChatMessageDto> _messages = new();
    private const int MaxMessages = 10;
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

