using System.Windows;

namespace WebGUI.Services
{
    /// <summary>
    /// Visar meddelanderutor som i WPF (Windows standardutseende). MessageBox.Show
    /// blockerar i WPF, så flera meddelanden i rad köas och visas ett i taget.
    /// </summary>
    public class MessageBoxService
    {
        public static MessageBoxService Instance { get; } = new MessageBoxService();

        public class Message
        {
            public required string Text { get; init; }
            public required string Caption { get; init; }
            public required MessageBoxButton Button { get; init; }
            public required MessageBoxImage Icon { get; init; }
            public TaskCompletionSource<MessageBoxResult> Result { get; } = new();
        }

        private readonly Queue<Message> _queue = new();

        public Message? Current => _queue.Count > 0 ? _queue.Peek() : null;

        public event Action? Changed;

        public Task<MessageBoxResult> ShowAsync(string text, string caption, MessageBoxButton button, MessageBoxImage icon)
        {
            var message = new Message { Text = text ?? string.Empty, Caption = caption ?? string.Empty, Button = button, Icon = icon };
            _queue.Enqueue(message);
            Changed?.Invoke();
            return message.Result.Task;
        }

        public void Close(MessageBoxResult result)
        {
            if (_queue.Count > 0)
            {
                _queue.Dequeue().Result.TrySetResult(result);
            }
            Changed?.Invoke();
        }
    }
}
