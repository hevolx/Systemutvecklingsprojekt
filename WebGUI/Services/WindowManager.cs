using System.ComponentModel;

namespace WebGUI.Services
{
    /// <summary>Ett öppet WPF-fönster: vilken Razor-vy som ritar det och dess DataContext.</summary>
    public sealed class OpenWindow
    {
        public required Type View { get; init; }
        public required object ViewModel { get; init; }
        public bool IsDialog { get; init; }
        internal TaskCompletionSource Closed { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    /// <summary>
    /// Håller reda på öppna fönster som Application.Current.Windows i WPF. Det första
    /// fönstret är huvudfönstret (inloggning eller rollens vy) och fyller sidan; övriga
    /// (Show/ShowDialog) ritas ovanpå i den ordning de öppnades. Det översta är det aktiva.
    /// </summary>
    public static class WindowManager
    {
        private static readonly List<OpenWindow> _windows = new();

        public static IReadOnlyList<OpenWindow> Windows => _windows;

        public static OpenWindow? Active => _windows.Count > 0 ? _windows[^1] : null;

        public static event Action? Changed;

        /// <summary>Motsvarar Window.Show().</summary>
        public static OpenWindow Show(Type view, object viewModel)
        {
            var window = new OpenWindow { View = view, ViewModel = viewModel };
            _windows.Add(window);
            NotifyChanged();
            return window;
        }

        /// <summary>Motsvarar Window.ShowDialog(): klar när fönstret stängs.</summary>
        public static Task ShowDialog(Type view, object viewModel)
        {
            var window = new OpenWindow { View = view, ViewModel = viewModel, IsDialog = true };
            _windows.Add(window);
            NotifyChanged();
            return window.Closed.Task;
        }

        public static void Close(OpenWindow? window)
        {
            if (window == null || !_windows.Remove(window)) return;
            window.Closed.TrySetResult();
            NotifyChanged();
        }

        public static void CloseAll()
        {
            var all = _windows.ToList();
            _windows.Clear();
            foreach (var window in all)
            {
                window.Closed.TrySetResult();
            }
            NotifyChanged();
        }

        public static void NotifyChanged()
        {
            Changed?.Invoke();
        }
    }
}
