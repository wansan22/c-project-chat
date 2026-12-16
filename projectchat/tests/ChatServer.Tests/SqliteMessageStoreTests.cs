using ChatShared;

namespace ChatServer.Tests;

public class SqliteMessageStoreTests : IAsyncLifetime
{
    private readonly string _dbPath;
    private readonly SqliteMessageStore _store;

    public SqliteMessageStoreTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"chat_test_{Guid.NewGuid()}.db");
        _store = new SqliteMessageStore($"Data Source={_dbPath};Pooling=False");
    }

    public async Task InitializeAsync()
    {
        await _store.InitializeAsync();
    }

    public Task DisposeAsync()
    {
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }

        return Task.CompletedTask;
    }

    [Fact]
    public async Task AddAsync_ShouldStoreMessagesAndReturnThemInOrder()
    {
        DateTimeOffset baseTime = new DateTimeOffset(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);
        ChatMessageDto msg1 = new ChatMessageDto("Alice", "Привет", baseTime);
        ChatMessageDto msg2 = new ChatMessageDto("Bob", "Как дела?", baseTime.AddSeconds(1));

        await _store.AddAsync(msg1);
        await _store.AddAsync(msg2);
        IReadOnlyList<ChatMessageDto> recent = await _store.GetRecentAsync();

        Assert.Equal(2, recent.Count);
        Assert.Equal("Alice", recent[0].Sender);
        Assert.Equal("Привет", recent[0].Text);
        Assert.Equal("Bob", recent[1].Sender);
        Assert.Equal("Как дела?", recent[1].Text);
    }

    [Fact]
    public async Task GetRecentAsync_WhenStoreIsEmpty_ShouldReturnEmptyList()
    {
        IReadOnlyList<ChatMessageDto> recent = await _store.GetRecentAsync();

        Assert.Empty(recent);
    }

    [Fact]
    public async Task AddAsync_WhenExactlyTenMessages_ShouldReturnAllTen()
    {
        DateTimeOffset baseTime = new DateTimeOffset(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);

        for (int i = 1; i <= 10; i++)
        {
            await _store.AddAsync(new ChatMessageDto($"User{i}", $"Сообщение {i}", baseTime.AddSeconds(i)));
        }

        IReadOnlyList<ChatMessageDto> recent = await _store.GetRecentAsync();

        Assert.Equal(10, recent.Count);
        Assert.Equal("Сообщение 1", recent[0].Text);
        Assert.Equal("Сообщение 10", recent[9].Text);
    }

    [Fact]
    public async Task AddAsync_WhenExceedingMaxMessages_ShouldReturnOnlyLatestTen()
    {
        DateTimeOffset baseTime = new DateTimeOffset(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);

        for (int i = 1; i <= 12; i++)
        {
            await _store.AddAsync(new ChatMessageDto($"User{i}", $"Сообщение {i}", baseTime.AddSeconds(i)));
        }

        IReadOnlyList<ChatMessageDto> recent = await _store.GetRecentAsync();

        Assert.Equal(10, recent.Count);
        Assert.Equal("Сообщение 3", recent[0].Text);
        Assert.Equal("Сообщение 4", recent[1].Text);
        Assert.Equal("Сообщение 12", recent[9].Text);
    }

    [Fact]
    public async Task GetRecentAsync_WhenReturnedListIsCleared_ShouldNotAffectDatabase()
    {
        DateTimeOffset baseTime = new DateTimeOffset(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);

        for (int i = 1; i <= 5; i++)
        {
            await _store.AddAsync(new ChatMessageDto($"User{i}", $"Сообщение {i}", baseTime.AddSeconds(i)));
        }

        IReadOnlyList<ChatMessageDto> firstRead = await _store.GetRecentAsync();
        List<ChatMessageDto> mutableList = Assert.IsType<List<ChatMessageDto>>(firstRead);
        mutableList.Clear();

        IReadOnlyList<ChatMessageDto> secondRead = await _store.GetRecentAsync();
        Assert.Equal(5, secondRead.Count);
    }
}