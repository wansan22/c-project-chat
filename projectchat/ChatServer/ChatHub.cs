using ChatServer;
using ChatShared;
using Microsoft.AspNetCore.SignalR;

namespace ChatServer;
public class ChatHub : Hub
{
    private readonly IMessageStore _messageStore;
    public ChatHub(IMessageStore messageStore)
    {
        _messageStore = messageStore;
    }
    public override async Task OnConnectedAsync()
    {
        IReadOnlyList<ChatMessageDto> history = await _messageStore.GetRecentAsync();
        await Clients.Caller.SendAsync("ReceiveHistory", history);
        await base.OnConnectedAsync(); 
    }
    public async Task SendMessage(string sender, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(sender))
        {
            return;
        }

        DateTimeOffset sentAt = DateTimeOffset.UtcNow;
        string cleansender = sender.Trim();
        ChatMessageDto message = new ChatMessageDto( cleansender, text.Trim(), sentAt ) ;

        await _messageStore.AddAsync(message);
        await Clients.All.SendAsync("ReceiveMessage", message);
    
    }
}
