using System.Globalization;

namespace WebGUI.Shared
{
    /// <summary>
    /// WPF-bindningar (StringFormat, konvertering i TextBox) använder en-US oavsett
    /// systemspråk, eftersom FrameworkElement.Language är en-US som standard. C#-kod i
    /// ViewModels formaterar däremot med systemets språk (sv-SE).
    /// </summary>
    public static class Fmt
    {
        public static readonly CultureInfo Wpf = CultureInfo.GetCultureInfo("en-US");

        /// <summary>Motsvarar StringFormat i en bindning, t.ex. Fmt.S("{0:C}", value).</summary>
        public static string S(string format, params object?[] args) => string.Format(Wpf, format, args);

        /// <summary>Värdet som en bindning utan StringFormat visar det (ToString med en-US).</summary>
        public static string V(object? value) => value switch
        {
            null => string.Empty,
            IFormattable f => f.ToString(null, Wpf),
            _ => value.ToString() ?? string.Empty
        };
    }
}
