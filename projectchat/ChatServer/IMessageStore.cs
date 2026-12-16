using ChatShared;

namespace ChatServer;

public interface IMessageStore
{
    Task InitializeAsync();
    Task AddAsync(ChatMessageDto message);
    Task<IReadOnlyList<ChatMessageDto>> GetRecentAsync(int limit = 10);
}