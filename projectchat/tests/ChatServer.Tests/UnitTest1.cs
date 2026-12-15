using Microsoft.AspNetCore.SignalR;
using ChatShared;

namespace ChatServer.Tests;

public class HistoryStoreTests
{
    [Fact]
    public void Add_ShouldStoreMessagesAndReturnThemInOrder()
    {
        var store = new HistoryStore();
        var msg1 = new ChatMessageDto("Alice", "Привет", DateTimeOffset.UtcNow);
        var msg2 = new ChatMessageDto("Bob", "Как дела?", DateTimeOffset.UtcNow);

        
        store.Add(msg1);
        store.Add(msg2);
        var recent = store.GetRecent();

        
        Assert.Equal(2, recent.Count);
        Assert.Equal("Alice", recent[0].Sender);
        Assert.Equal("Привет", recent[0].Text);
        Assert.Equal("Bob", recent[1].Sender);
        Assert.Equal("Как дела?", recent[1].Text);
    }

    [Fact]
    public void Add_WhenExceedingMaxMessages_ShouldEvictOldestMessages()
    {
       
        var store = new HistoryStore(); 

        
        for (int i = 1; i <= 12; i++)
        {
            store.Add(new ChatMessageDto($"User{i}", $"Сообщение {i}", DateTimeOffset.UtcNow));
        }

        var recent = store.GetRecent();

   
        Assert.Equal(10, recent.Count);
        Assert.Equal("Сообщение 3", recent[0].Text);
        Assert.Equal("Сообщение 4", recent[1].Text);
        Assert.Equal("Сообщение 5", recent[2].Text);
    }
    [Fact]
    public void EmptyHistoryStore()
    {
        var store = new HistoryStore();
        var recent = store.GetRecent();
        Assert.Empty(recent);
    }
    [Fact]
    public void SendMessageValid()
    {
        HistoryStore x = new HistoryStore();
        ChatHub H = new ChatHub(x);
        H.SendMessage("Kirill","message");
        var y = x.GetRecent();
        Assert.Single(y);
    }
    [Fact]
    public void bordefof10()
    {
        HistoryStore x = new HistoryStore();
        for (int i = 0; i < 10 ; i++)
        {
            x.Add(new ChatMessageDto($"user {i+1}", $"Сообщение {i+1}", DateTimeOffset.UtcNow));
        }
         var count = x.GetRecent();
        Assert.Equal(10,count.Count);
    }
 
    [Fact]
    public void statecheck()
    {
        HistoryStore forcheck = new HistoryStore();
        for (int i = 0; i < 5; i++)
        {
            forcheck.Add(new ChatMessageDto($"user {i+1}", $"Сообщение {i+1}", DateTimeOffset.UtcNow));
        }
        IReadOnlyList<ChatMessageDto> forclear = forcheck.GetRecent();
        var multablelist = Assert.IsType<List<ChatMessageDto>>(forclear);
        multablelist.Clear();
        

        var afterClear = forcheck.GetRecent();
        Assert.Equal(5, afterClear.Count);
        
    }
      
}
