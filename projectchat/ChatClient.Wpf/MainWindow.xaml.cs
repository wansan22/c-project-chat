using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.AspNetCore.SignalR.Client;

namespace ChatClient.Wpf;

public record ChatMessageDto(string Sender, string Text, DateTimeOffset SentAt);
public partial class MainWindow : Window
{
    private const string HubUrl = "http://localhost:5182/hubs/cha";
    private readonly HubConnection _connection;
    private readonly ObservableCollection<string> _messages = new();
    
    public MainWindow()
    {
        InitializeComponent();
        MessagesList.ItemsSource = _messages;

        _connection = new HubConnectionBuilder().WithUrl(HubUrl).WithAutomaticReconnect().Build();
        _connection.On<ChatMessageDto>("RecieveMessage", HandleIncomingMessages);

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
    private async void HandleIncomingMessages(ChatMessageDto message)
    {
        var localtime = message.SentAt.ToLocalTime();
        var line = $"[{localtime:HH:mm:ss} {message.Sender}: {message.Text}]";
        Dispatcher.Invoke(() => _messages.Add(line));
    }

    private async Task SendCurrentMessageAsync()
    {
        var text = MessageBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(text) == true || _connection.State != HubConnectionState.Connected)
        {
            return;
        }
        MessageBox.Clear();
        await _connection.InvokeAsync("SendMessage",SenderBox.Text, text);

    }
    
    private async void SendButton_Click(object sender, RoutedEventArgs e)
    {
        await SendCurrentMessageAsync();
    }

    private async void MessageBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            await SendCurrentMessageAsync();
        }
    }

}