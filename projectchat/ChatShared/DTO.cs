namespace ChatShared;

public record ChatMessageDto(string Sender, string Text, DateTimeOffset SentAt);