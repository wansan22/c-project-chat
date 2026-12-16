using ChatShared;

namespace ChatClient.Wpf;

public sealed record ChatDisplayItem(string Prefix, string Text)
{
    public static ChatDisplayItem FromDto(ChatMessageDto message, bool isHistory)
    {
        DateTimeOffset localTime = message.SentAt.ToLocalTime();
        string prefix = isHistory
            ? $"[История {localTime:HH:mm:ss} {message.Sender}]"
            : $"[{localTime:HH:mm:ss} {message.Sender}]";

        return new ChatDisplayItem(prefix, message.Text);
    }
}