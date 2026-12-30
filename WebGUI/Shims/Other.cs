// Övriga webbmotsvarigheter för typer som de länkade filerna refererar till.

namespace QuestPDF.Infrastructure
{
    // IStatisticsPDFService har using QuestPDF.Infrastructure men använder inga typer därifrån
    internal static class Placeholder { }
}

namespace QuestPDF.Helpers
{
    // CustomerManagementViewModel har using static QuestPDF.Helpers.Colors utan att använda den
    public static class Colors { }
}

namespace System.Diagnostics
{
    /// <summary>
    /// OrderViewModel öppnar den sparade bongen med Process.Start. I webbläsaren finns inga
    /// processer, så filen (HTML, se KitchenOrderPDFService) visas i utskriftsdialogen i stället.
    /// Typen i källkoden har företräde framför ramverkets Process (varning CS0436).
    /// </summary>
    public class Process
    {
        public static Process? Start(ProcessStartInfo startInfo)
        {
            var path = startInfo.FileName;
            if (!string.IsNullOrEmpty(path) && IO.File.Exists(path))
            {
                WebGUI.Services.Browser.Print(IO.File.ReadAllText(path));
            }
            return null;
        }
    }

    /// <summary>I webbläsaren kastar ramverkets ProcessStartInfo PlatformNotSupportedException.</summary>
    public class ProcessStartInfo
    {
        public string FileName { get; set; } = string.Empty;
        public bool UseShellExecute { get; set; }
    }
}

namespace EmployeePresentation.View
{
    // Några ViewModels har using EmployeePresentation.View utan att använda vyerna
    internal static class Placeholder { }
}

namespace EmployeePresentation.View.UserControls
{
    internal static class Placeholder { }
}
