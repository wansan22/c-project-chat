using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.AspNetCore.SignalR.Client;
using ChatShared;
using System.Linq;

namespace ChatClient.Wpf;

public partial class MainWindow : Window
{
    private readonly HubConnection _connection;
    private readonly ObservableCollection<ChatDisplayItem> _messages = new();

    public MainWindow()
    {
        InitializeComponent();
        MessagesList.ItemsSource = _messages;

        _connection = CreateHubConnection();
        Loaded += MainWindow_Loaded;
        Closed += MainWindow_Closed;
    }

    private HubConnection CreateHubConnection()
    {
        HubConnection connection = new HubConnectionBuilder()
            .WithUrl(ChatMethods.HubUrl)
            .WithAutomaticReconnect()
            .Build();

        connection.On<ChatMessageDto>(ChatMethods.ReceiveMessage, HandleIncomingMessage);
        connection.On<List<ChatMessageDto>>(ChatMethods.ReceiveHistory, HandleIncomingHistory);

    connection.Reconnecting += _ =>
    {
        Dispatcher.InvokeAsync(() => SetConnectedState("Переподключение...", isEnabled: false));
        return Task.CompletedTask;
    };

    connection.Reconnected +=  _ =>
    {
        Dispatcher.InvokeAsync(() => SetConnectedState("Подключено", isEnabled: true));
        return Task.CompletedTask;
    };

    connection.Closed += _ =>
    {
        Dispatcher.InvokeAsync(() => SetConnectedState("Отключено от сервера", isEnabled: false));
        return Task.CompletedTask;

    };

    return connection;
    
    }
    
    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
    {
        await _connection.StartAsync();
        SetConnectedState("Подключено", isEnabled: true);
    }
    catch (Exception ex)
    {
        SetConnectedState($"Ошибка подключения: {ex.Message}", isEnabled: false);
    }
    }
    private async void MainWindow_Closed(object? sender, EventArgs e)
    {
        await _connection.DisposeAsync();
    }
    private void SetConnectedState(string status, bool isEnabled)
    {
        StatusText.Text = status;
        SendButton.IsEnabled = isEnabled;
    }
    private void HandleIncomingMessage(ChatMessageDto message)
    {
        ChatDisplayItem item = ChatDisplayItem.FromDto(message, isHistory: false);
        Dispatcher.Invoke(() => AppendMessageToUi(item));
    }
    private void AppendMessageToUi(ChatDisplayItem item)
    {
        _messages.Add(item);
        MessagesList.ScrollIntoView(item);
    }

    private void HandleIncomingHistory(List<ChatMessageDto> history)
    {
        List<ChatDisplayItem> items = history
        .Select(msg => ChatDisplayItem.FromDto(msg, isHistory: true))
        .ToList();
        Dispatcher.Invoke(() => AppendHistoryToUi(items));
    }
    private void AppendHistoryToUi(List<ChatDisplayItem> items)
    {
        _messages.Clear();
        foreach (ChatDisplayItem item in items)
        {
            _messages.Add(item);
        }

        if (items.Count > 0)
        {
            MessagesList.ScrollIntoView(items[^1]);
        }
    }

    private bool IsConnected() => _connection.State == HubConnectionState.Connected;

    private bool TryGetMessageInput(out string sender, out string text)
    {
        sender = SenderBox.Text.Trim();
        text = MessageBox.Text.Trim();

        return !string.IsNullOrWhiteSpace(sender) && !string.IsNullOrWhiteSpace(text);
    }

    private async Task SendCurrentMessageAsync()
    {
        if ( !IsConnected() )
        {
            StatusText.Text = "Нет подключения к серверу";
            return;
        }
        if ( !TryGetMessageInput(out string sender, out string text))
        {
            return;
        }
        
        try 
        {
            await _connection.InvokeAsync(ChatMethods.SendMessage, sender, text);
            MessageBox.Clear();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Не удалось отправить сообщение: {ex.Message}";
        }
    }

    private async void SendButton_Click(object sender, RoutedEventArgs e)
    {
        await SendCurrentMessageAsync(); 
    }

    private async void MessageBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
        {
            e.Handled = true;
            await SendCurrentMessageAsync();
        }
    }
}