// Webbmotsvarigheter till de WPF-typer som ViewModels, tjänster och konverterare i
// EmployeePresentation använder. Med dem kan filerna länkas in i webbversionen oförändrade.
using System.Globalization;

namespace System.Windows
{
    public enum Visibility
    {
        Visible = 0,
        Hidden = 1,
        Collapsed = 2
    }

    public enum MessageBoxButton
    {
        OK = 0,
        OKCancel = 1,
        YesNoCancel = 3,
        YesNo = 4
    }

    public enum MessageBoxImage
    {
        None = 0,
        Error = 16,
        Question = 32,
        Warning = 48,
        Information = 64
    }

    public enum MessageBoxResult
    {
        None = 0,
        OK = 1,
        Cancel = 2,
        Yes = 6,
        No = 7
    }

    /// <summary>
    /// MessageBox.Show blockerar i WPF. I webbläsaren går det inte, så rutan visas
    /// och koden fortsätter direkt (resultatet blir standardknappen). Ja/Nej-frågor
    /// går i stället via IMessageService.ShowConfirmationMessageAsync.
    /// </summary>
    public static class MessageBox
    {
        public static MessageBoxResult Show(string messageBoxText)
            => Show(messageBoxText, string.Empty, MessageBoxButton.OK, MessageBoxImage.None);

        public static MessageBoxResult Show(string messageBoxText, string caption)
            => Show(messageBoxText, caption, MessageBoxButton.OK, MessageBoxImage.None);

        public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button)
            => Show(messageBoxText, caption, button, MessageBoxImage.None);

        public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon)
            => Show(messageBoxText, caption, button, icon, button == MessageBoxButton.YesNo ? MessageBoxResult.Yes : MessageBoxResult.OK);

        public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult)
        {
            _ = WebGUI.Services.MessageBoxService.Instance.ShowAsync(messageBoxText, caption, button, icon);
            return defaultResult;
        }
    }

    /// <summary>Används bara för Application.Current.Dispatcher.HasShutdownStarted.</summary>
    public class Application
    {
        public static Application Current { get; } = new Application();
        public Threading.Dispatcher Dispatcher { get; } = new Threading.Dispatcher();
    }

    /// <summary>INavigationService.CloseCurrentWindow(Window) tar ett fönster som parameter.</summary>
    public class Window
    {
    }
}

namespace System.Windows.Threading
{
    public class Dispatcher
    {
        public bool HasShutdownStarted => false;
    }

    /// <summary>
    /// DispatcherTimer på System.Threading.Timer. I WebAssembly finns bara en tråd,
    /// så Tick körs på samma tråd som gränssnittet, precis som i WPF.
    /// </summary>
    public class DispatcherTimer
    {
        private System.Threading.Timer? _timer;

        public TimeSpan Interval { get; set; }
        public bool IsEnabled => _timer != null;
        public event EventHandler? Tick;

        public void Start()
        {
            Stop();
            var period = Interval <= TimeSpan.Zero ? TimeSpan.FromMilliseconds(1) : Interval;
            _timer = new System.Threading.Timer(_ => OnTick(), null, period, period);
        }

        public void Stop()
        {
            _timer?.Dispose();
            _timer = null;
        }

        private void OnTick()
        {
            if (_timer == null)
                return;
            // Ingen tvingad omritning: ändringar som syns i UI når vyerna via PropertyChanged
            Tick?.Invoke(this, EventArgs.Empty);
        }
    }
}

namespace System.Windows.Data
{
    public interface IValueConverter
    {
        object? Convert(object? value, Type targetType, object? parameter, CultureInfo? culture);
        object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo? culture);
    }
}

namespace System.Windows.Media
{
    public readonly struct Color
    {
        public byte A { get; }
        public byte R { get; }
        public byte G { get; }
        public byte B { get; }

        private Color(byte a, byte r, byte g, byte b)
        {
            A = a; R = r; G = g; B = b;
        }

        public static Color FromRgb(byte r, byte g, byte b) => new Color(255, r, g, b);
        public static Color FromArgb(byte a, byte r, byte g, byte b) => new Color(a, r, g, b);

        public string ToCss() => A == 255
            ? $"#{R:X2}{G:X2}{B:X2}"
            : $"rgba({R},{G},{B},{(A / 255.0).ToString("0.###", CultureInfo.InvariantCulture)})";

        public override string ToString() => $"#{A:X2}{R:X2}{G:X2}{B:X2}";
    }

    public abstract class Brush
    {
        public abstract string ToCss();
        public override string ToString() => ToCss();
    }

    public class SolidColorBrush : Brush
    {
        public Color Color { get; }

        public SolidColorBrush(Color color)
        {
            Color = color;
        }

        public override string ToCss() => Color.ToCss();
    }

    public static class Brushes
    {
        public static SolidColorBrush Transparent { get; } = new SolidColorBrush(Color.FromArgb(0, 255, 255, 255));
        public static SolidColorBrush Black { get; } = new SolidColorBrush(Color.FromRgb(0, 0, 0));
        public static SolidColorBrush White { get; } = new SolidColorBrush(Color.FromRgb(255, 255, 255));
        public static SolidColorBrush Gray { get; } = new SolidColorBrush(Color.FromRgb(128, 128, 128));
    }
}

namespace System.Windows.Media.Imaging
{
    // LoginViewModel har using System.Windows.Media.Imaging men använder inga typer därifrån
    public class BitmapImage
    {
    }
}

namespace System.Windows.Controls
{
    /// <summary>
    /// AdminViewModel.AddEmployee tar emot PasswordBox som CommandParameter.
    /// Webbvyn skickar ett objekt med samma två medlemmar.
    /// </summary>
    public class PasswordBox
    {
        public string Password { get; set; } = string.Empty;
        public void Clear() => Password = string.Empty;
    }
}

namespace Microsoft.Win32
{
    /// <summary>
    /// Filväljaren i EmailView sköts av webbvyn (InputFile), som sätter
    /// AttachmentFilePath/AttachmentFileName på EmailViewModel direkt.
    /// </summary>
    public class OpenFileDialog
    {
        public string Title { get; set; } = string.Empty;
        public string Filter { get; set; } = string.Empty;
        public string InitialDirectory { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public bool? ShowDialog() => false;
    }
}
