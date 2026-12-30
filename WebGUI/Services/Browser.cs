using Microsoft.JSInterop;

namespace WebGUI.Services
{
    /// <summary>
    /// Åtkomst till webbläsaren (JavaScript) för tjänster som skapas utanför
    /// Razor-komponenter, t.ex. med new i en ViewModel. Sätts i Program.cs.
    /// </summary>
    public static class Browser
    {
        public static IJSInProcessRuntime Js { get; set; } = default!;

        /// <summary>Laddar ner en fil, motsvarar att WPF-versionen sparade filen på disk.</summary>
        public static void Download(string fileName, byte[] content, string contentType)
        {
            Js.InvokeVoid("restonation.download", fileName, contentType, content);
        }

        /// <summary>Visar ett HTML-dokument i webbläsarens utskriftsdialog (ersätter PDF-filerna).</summary>
        public static void Print(string html)
        {
            Js.InvokeVoid("restonation.print", html);
        }
    }
}
