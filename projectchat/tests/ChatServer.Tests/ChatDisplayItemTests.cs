using ChatShared;

namespace ChatServer.Tests;

public class ChatDisplayItemTests
{
    [Fact]
    public void FromDto_WhenNotHistory_ShouldFormatPrefixWithoutHistoryTag()
    {
        DateTimeOffset sentAt = new DateTimeOffset(2026, 12, 16, 12, 30, 45, TimeSpan.Zero);
        ChatMessageDto dto = new ChatMessageDto("Kirill", "Привет!", sentAt);
        string expectedTime = sentAt.ToLocalTime().ToString("HH:mm:ss");

        ChatDisplayItem item = ChatDisplayItem.FromDto(dto, isHistory: false);

        Assert.Equal($"[{expectedTime} Kirill]", item.Prefix);
        Assert.Equal("Привет!", item.Text);
    }

    [Fact]
    public void FromDto_WhenHistory_ShouldIncludeHistoryTagInPrefix()
    {
        DateTimeOffset sentAt = new DateTimeOffset(2026, 12, 16, 12, 30, 45, TimeSpan.Zero);
        ChatMessageDto dto = new ChatMessageDto("Alice", "Старое сообщение", sentAt);
        string expectedTime = sentAt.ToLocalTime().ToString("HH:mm:ss");

        ChatDisplayItem item = ChatDisplayItem.FromDto(dto, isHistory: true);

        Assert.Equal($"[История {expectedTime} Alice]", item.Prefix);
        Assert.Equal("Старое сообщение", item.Text);
    }
}