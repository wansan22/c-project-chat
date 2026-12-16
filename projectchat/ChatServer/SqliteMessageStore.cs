using ChatShared;
using Microsoft.Data.Sqlite;

namespace ChatServer;

public sealed class SqliteMessageStore : IMessageStore
{
    private readonly string _connectionString;

    public SqliteMessageStore(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task InitializeAsync()
    {
        await using SqliteConnection connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Messages (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Sender TEXT NOT NULL,
                Text TEXT NOT NULL,
                SentAt TEXT NOT NULL
            );
            """;

        await command.ExecuteNonQueryAsync();
    }

    public async Task AddAsync(ChatMessageDto message)
    {
        await using SqliteConnection connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Messages (Sender, Text, SentAt)
            VALUES ($sender, $text, $sentAt);
            """;

        command.Parameters.AddWithValue("$sender", message.Sender);
        command.Parameters.AddWithValue("$text", message.Text);
        command.Parameters.AddWithValue("$sentAt", message.SentAt.ToString("O"));

        await command.ExecuteNonQueryAsync();
    }

    public async Task<IReadOnlyList<ChatMessageDto>> GetRecentAsync(int limit = 10)
    {
        List<ChatMessageDto> messages = new List<ChatMessageDto>();

        await using SqliteConnection connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT Sender, Text, SentAt
            FROM Messages
            ORDER BY Id DESC
            LIMIT $limit;
            """;

        command.Parameters.AddWithValue("$limit", limit);

        await using SqliteDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            string sender = reader.GetString(0);
            string text = reader.GetString(1);
            DateTimeOffset sentAt = DateTimeOffset.Parse(reader.GetString(2));

            messages.Add(new ChatMessageDto(sender, text, sentAt));
        }

        messages.Reverse();
        return messages;
    }
}