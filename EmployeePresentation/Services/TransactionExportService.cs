using Datalayer;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using System.IO;
using System.Text;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att exportera transaktioner till bokföringsfiler
    /// Följer Single Responsibility - Ansvarar endast för export av transaktioner
    /// </summary>
    public class TransactionExportService : ITransactionExportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TransactionExportService()
        {
            _unitOfWork = new UnitOfWork();
        }

        public TransactionExportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Exporterar dagens transaktioner till CSV-fil
        /// </summary>
        public string ExportTodayTransactionsToCSV(int restaurantId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var transactions = GetTodayTransactions(restaurantId, today);

            var csv = new StringBuilder();
            csv.AppendLine("Datum,Tid,OrderID,Bord,Produkt,Kategori,Antal,Pris,Moms,TotalBelopp,TotalMoms,Servitör");

            foreach (var transaction in transactions)
            {
                csv.AppendLine($"{transaction.Date:yyyy-MM-dd}," +
                              $"{transaction.Time:HH:mm:ss}," +
                              $"{transaction.OrderId}," +
                              $"{transaction.TableNumber}," +
                              $"\"{transaction.ProductName}\"," +
                              $"{transaction.Category}," +
                              $"{transaction.Quantity}," +
                              $"{transaction.PricePerUnit:F2}," +
                              $"{transaction.VATPerUnit:F2}," +
                              $"{transaction.TotalAmount:F2}," +
                              $"{transaction.TotalVAT:F2}," +
                              $"\"{transaction.WaiterName}\"");
            }

            return csv.ToString();
        }

        /// <summary>
        /// Sparar bokföringsfil till disk
        /// </summary>
        public string SaveTransactionFile(int restaurantId, string content, string format)
        {
            var today = DateTime.Today;
            var fileName = $"Bokforing_{restaurantId}_{today:yyyyMMdd}.{format.ToLower()}";
            var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var restoNationFolder = Path.Combine(documentsPath, "RestoNation", "Bokforing");
            
            // Skapa mapp om den inte finns
            Directory.CreateDirectory(restoNationFolder);
            
            var filePath = Path.Combine(restoNationFolder, fileName);
            File.WriteAllText(filePath, content);

            return filePath;
        }

        /// <summary>
        /// Hämtar alla transaktioner för en specifik dag
        /// </summary>
        private List<TransactionRecord> GetTodayTransactions(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            var orders = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null &&
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .OrderBy(o => o.CreatedAt)
                .ToList();

            var transactions = new List<TransactionRecord>();

            foreach (var order in orders)
            {
                foreach (var orderItem in order.OrderItems)
                {
                    transactions.Add(new TransactionRecord
                    {
                        Date = DateOnly.FromDateTime(order.CreatedAt),
                        Time = TimeOnly.FromDateTime(order.CreatedAt),
                        OrderId = order.OrderId,
                        TableNumber = order.Table?.TableId ?? 0,
                        ProductName = orderItem.MenuItem.Name,
                        Category = orderItem.MenuItem.Category.ToString(),
                        Quantity = orderItem.Quantity,
                        PricePerUnit = orderItem.MenuItem.Price,
                        VATPerUnit = orderItem.MenuItem.VAT,
                        TotalAmount = orderItem.Quantity * orderItem.MenuItem.Price,
                        TotalVAT = orderItem.Quantity * orderItem.MenuItem.VAT,
                        WaiterName = order.Employee != null ? 
                            $"{order.Employee.FirstName} {order.Employee.LastName}" : "Okänd"
                    });
                }
            }

            return transactions;
        }
    }

    /// <summary>
    /// Representerar en transaktion för bokföring
    /// </summary>
    public class TransactionRecord
    {
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        public int OrderId { get; set; }
        public int TableNumber { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal VATPerUnit { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalVAT { get; set; }
        public string WaiterName { get; set; } = string.Empty;
    }
}
