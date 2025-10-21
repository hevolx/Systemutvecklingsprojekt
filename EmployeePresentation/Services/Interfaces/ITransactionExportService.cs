using System.IO;
using System.Text;
using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface ITransactionExportService
    {
        /// <summary>
        /// Exporterar dagens transaktioner till CSV-fil
        /// </summary>
        string ExportTodayTransactionsToCSV(int restaurantId);
        

        /// <summary>
        /// Sparar bokföringsfil till disk
        /// </summary>
        string SaveTransactionFile(int restaurantId, string content, string format);


        /// <summary>
        /// Hämtar alla transaktioner för en specifik dag
        /// </summary>
        List<TransactionRecord> GetTodayTransactions(int restaurantId, DateOnly date);
        
    }
}
