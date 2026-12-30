using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att exportera kundlister till CSV-format
    /// Följer samma arkitektur som TransactionExportService
    /// </summary>
    public class CustomerExportService : ICustomerExportService
    {
        /// <summary>
        /// Exporterar kunder till CSV-format
        /// Endast lojalitetsmedlemmar med e-post exporteras (GDPR-kompatibel)
        /// Format: Förnamn,Efternamn,E-post,Telefon,Restaurang,Lojalitetsnivå,Lojalitetspoäng
        /// </summary>
        public string ExportCustomersToCSV(IEnumerable<Customer> customers)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Förnamn,Efternamn,E-post,Telefon,Restaurang,Lojalitetsnivå,Lojalitetspoäng");

            // Filtrera endast lojalitetsmedlemmar med e-post
            var loyaltyCustomers = customers
                .Where(c => c.IsLoyaltyMember && !string.IsNullOrWhiteSpace(c.Email))
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName);

            foreach (var customer in loyaltyCustomers)
            {
                csv.AppendLine($"{customer.FirstName}," +
                    $"{customer.LastName}," +
                    $"{customer.Email}," +
                    $"{customer.PhoneNumber}," +
                    $"{customer.Restaurant?.Name}," +
                    $"{GetLoyaltyLevelName(customer.LoyaltyLevel)}," +
                    $"{customer.LoyaltyPoints}");
            }

            return csv.ToString();
        }

        /// <summary>
        /// Sparar exporterad kundlista till disk
        /// Sparas i RestoNation/Marketing-mappen med tidsstämpel
        /// </summary>
        public string SaveCustomerExportFile(string content, string purpose = "MarketingList")
        {
            var now = DateTime.Now;
            var fileName = $"KundLista_{purpose}_{now:yyyyMMdd_HHmmss}.csv";
            var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var restoNationFolder = Path.Combine(documentsPath, "RestoNation", "Marketing");

            // Skapa mapp om den inte finns
            Directory.CreateDirectory(restoNationFolder);

            var filePath = Path.Combine(restoNationFolder, fileName);
            File.WriteAllText(filePath, content, Encoding.UTF8);

            return filePath;
        }

        /// <summary>
        /// Konverterar LoyaltyLevel enum till läsbar text
        /// </summary>
        private string GetLoyaltyLevelName(Customer.Loyalty loyaltyLevel)
        {
            return loyaltyLevel switch
            {
                Customer.Loyalty.None => "Ingen",
                Customer.Loyalty.Bronze => "Brons",
                Customer.Loyalty.Silver => "Silver",
                Customer.Loyalty.Gold => "Guld",
                _ => "Okänd"
            };
        }
    }
}
