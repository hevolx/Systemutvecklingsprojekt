using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;

namespace WebGUI.Services
{
    /// <summary>Hemmappen i webbläsarens (minnesbaserade) filsystem, motsvarar Dokument i Windows.</summary>
    public static class WebPaths
    {
        public static string Documents
        {
            get
            {
                var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                return string.IsNullOrEmpty(path) ? "/home/web_user/Documents" : path;
            }
        }
    }

    /// <summary>
    /// Kör den oförändrade CustomerExportService och laddar dessutom ner den sparade filen,
    /// eftersom en fil som "sparas" i webbläsaren annars aldrig når användaren.
    /// </summary>
    public class DownloadingCustomerExportService : ICustomerExportService
    {
        private readonly CustomerExportService _inner = new();

        public string ExportCustomersToCSV(IEnumerable<Customer> customers) => _inner.ExportCustomersToCSV(customers);

        public string SaveCustomerExportFile(string content, string purpose = "MarketingList")
        {
            var path = _inner.SaveCustomerExportFile(content, purpose);
            Browser.Download(Path.GetFileName(path), File.ReadAllBytes(path), "text/csv");
            return path;
        }
    }

    /// <summary>Som ovan, för bokföringsfilen.</summary>
    public class DownloadingTransactionExportService : ITransactionExportService
    {
        private readonly TransactionExportService _inner;

        public DownloadingTransactionExportService()
        {
            _inner = new TransactionExportService();
        }

        public string ExportTodayTransactionsToCSV(int restaurantId) => _inner.ExportTodayTransactionsToCSV(restaurantId);

        public string SaveTransactionFile(int restaurantId, string content, string format)
        {
            var path = _inner.SaveTransactionFile(restaurantId, content, format);
            Browser.Download(Path.GetFileName(path), File.ReadAllBytes(path), "text/csv");
            return path;
        }
    }
}
