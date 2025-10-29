using Entities.Model;
using System.Collections.Generic;

namespace EmployeePresentation.Services.Interfaces
{
    /// <summary>
    /// Service för att exportera kundlister till CSV-format
    /// Följer samma mönster som ITransactionExportService
    /// </summary>
    public interface ICustomerExportService
    {
        /// <summary>
        /// Exporterar kunder till CSV-format
        /// Format: Förnamn,Efternamn,E-post,Telefon,Restaurang,Lojalitetsnivå,Lojalitetspoäng
        /// </summary>
        string ExportCustomersToCSV(IEnumerable<Customer> customers);

        /// <summary>
        /// Sparar exporterad kundlista till disk
        /// Sparas i RestoNation/Marketing-mappen med tidsstämpel
        /// </summary>
        string SaveCustomerExportFile(string content, string purpose = "MarketingList");
    }
}
