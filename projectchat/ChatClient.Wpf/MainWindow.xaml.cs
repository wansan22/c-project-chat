using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.AspNetCore.SignalR.Client;

namespace ChatClient.Wpf;

public record ChatMessageDto(string Sender, string Text, DateTimeOffset SentAt);

public partial class MainWindow : Window
{
    private const string HubUrl = "http://localhost:5182/hubs/chat";
    private readonly HubConnection _connection;
    private readonly ObservableCollection<ChatDisplayItem> _messages = new();

    public sealed record ChatDisplayItem(string Prefix, string Text);

    public MainWindow()
    {
        InitializeComponent();
        MessagesList.ItemsSource = _messages;

        _connection = new HubConnectionBuilder()
            .WithUrl(HubUrl)
            .WithAutomaticReconnect()
            .Build();

        _connection.On<ChatMessageDto>("ReceiveMessage", HandleIncomingMessage);
        _connection.On<List<ChatMessageDto>>("ReceiveHistory", HandleIncomingHistory);

        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await _connection.StartAsync();
            StatusText.Text = "Подключено";
            SendButton.IsEnabled = true;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка подключения : {ex.Message}";
        }
    }

    private void HandleIncomingMessage(ChatMessageDto message)
    {
        Dispatcher.Invoke(() =>
        {
            var item = FormatMessage(message, isHistory: false);
            _messages.Add(item);
            MessagesList.ScrollIntoView(item);
        });
    }

    private void HandleIncomingHistory(List<ChatMessageDto> history)
    {
        Dispatcher.Invoke(() =>
        {
            ChatDisplayItem? lastItem = null;
            foreach (var msg in history)
            {
                lastItem = FormatMessage(msg, isHistory: true);
                _messages.Add(lastItem);
            }

            if (lastItem is not null)
            {
                MessagesList.ScrollIntoView(lastItem);
            }
        });
    }

    private static ChatDisplayItem FormatMessage(ChatMessageDto msg, bool isHistory)
    {
        var localTime = msg.SentAt.ToLocalTime();
        var prefix = isHistory
            ? $"[ История {localTime:HH:mm:ss} {msg.Sender}]"
            : $"[{localTime:HH:mm:ss} {msg.Sender}]";

        return new ChatDisplayItem(prefix, msg.Text);
    }

    private async Task SendCurrentMessageAsync()
    {
        var text = MessageBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(text) || _connection.State != HubConnectionState.Connected)
        {
            return;
        }

        MessageBox.Clear();
        await _connection.InvokeAsync("SendMessage", SenderBox.Text, text);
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