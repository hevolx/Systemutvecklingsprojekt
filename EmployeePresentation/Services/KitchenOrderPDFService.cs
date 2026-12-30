using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.IO;
using System.Linq;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att generera PDF-bongar för köket
    /// Följer Single Responsibility - Ansvarar endast för PDF-generering av bongar
    /// </summary>
    public class KitchenOrderPDFService : IKitchenOrderPDFService
    {
        public KitchenOrderPDFService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        /// <summary>
        /// Genererar en bong-PDF för köket
        /// </summary>
        public byte[] GenerateKitchenOrder(Order order, Booking booking)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    // Använd kvittorullformat (80mm bred, 297mm hög)
                    page.Size(226.77f, 841.89f); // 80mm = 226.77 points, 297mm = 841.89 points
                    page.Margin(14.17f); // 5mm = 14.17 points
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Content().Element(c => ComposeKitchenOrder(c, order, booking));
                });
            });

            return document.GeneratePdf();
        }

        /// <summary>
        /// Sparar bong-PDF till disk och returnerar sökvägen
        /// </summary>
        public string SaveKitchenOrderPDF(Order order, Booking booking)
        {
            var pdfBytes = GenerateKitchenOrder(order, booking);

            var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var bongsFolder = Path.Combine(documentsPath, "RestoNation", "Bongar");
            Directory.CreateDirectory(bongsFolder);

            var tableInfo = booking.Type == Booking.BookingType.Takeaway
                ? "Takeaway"
                : $"Bord{booking.Table?.TableNumber ?? 0}";

            var fileName = $"Bong_{tableInfo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var filePath = Path.Combine(bongsFolder, fileName);

            File.WriteAllBytes(filePath, pdfBytes);
            return filePath;
        }

        // ==================== PRIVATA HJÄLPMETODER ====================

        private void ComposeKitchenOrder(IContainer container, Order order, Booking booking)
        {
            container.Column(column =>
            {
                column.Spacing(5);

                // Header
                column.Item().Element(c => ComposeHeader(c, booking));

                // Avdelare
                column.Item().BorderBottom(2).BorderColor(Colors.Black);

                // Orderitems
                column.Item().Element(c => ComposeOrderItems(c, order));

                // Avdelare
                column.Item().BorderBottom(1).BorderColor(Colors.Grey.Medium);

                // Specialönskemål (om finns)
                if (!string.IsNullOrWhiteSpace(booking.SpecialRequests))
                {
                    column.Item().Element(c => ComposeSpecialRequests(c, booking.SpecialRequests));
                }

                // Footer
                column.Item().Element(c => ComposeFooter(c));
            });
        }

        private void ComposeHeader(IContainer container, Booking booking)
        {
            container.Column(column =>
            {
                // Restaurangnamn
                column.Item().AlignCenter().Text("KÖKSORDER")
                    .FontSize(16)
                    .Bold();

                // Restaurang info
                if (booking.Restaurant != null)
                {
                    column.Item().AlignCenter().Text(booking.Restaurant.Name)
                        .FontSize(12)
                        .SemiBold();
                }

                column.Item().PaddingTop(5);

                // Bord/Takeaway info
                var tableInfo = booking.Type == Booking.BookingType.Takeaway
                    ? "TAKEAWAY"
                    : $"BORD {booking.Table?.TableNumber ?? 0}";

                column.Item().AlignCenter().Text(tableInfo)
                    .FontSize(20)
                    .Bold()
                    .FontColor(Colors.Red.Darken2);

                // Antal gäster (om inte takeaway)
                if (booking.Type != Booking.BookingType.Takeaway)
                {
                    column.Item().AlignCenter().Text($"Gäster: {booking.NumberOfGuests}")
                        .FontSize(11);
                }

                // Datum och tid
                column.Item().AlignCenter().Text($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}")
                    .FontSize(9);

                // Servitör
                if (booking.Employee != null)
                {
                    column.Item().AlignCenter().Text($"Servitör: {booking.Employee.FirstName}")
                        .FontSize(9);
                }
            });
        }

        private void ComposeOrderItems(IContainer container, Order order)
        {
            container.Column(column =>
            {
                column.Item().PaddingTop(5).Text("BESTÄLLNING:")
                    .FontSize(12)
                    .Bold();

                if (order.OrderItems != null && order.OrderItems.Any())
                {
                    // Gruppera efter kategori för att underlätta för köket
                    var foodItems = order.OrderItems
                        .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Middag ||
                                     oi.MenuItem.Category == MenuItem.MenuItemCategory.Lunch)
                        .ToList();

                    var drinkItems = order.OrderItems
                        .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Dryck ||
                                     oi.MenuItem.Category == MenuItem.MenuItemCategory.Alkoholdryck)
                        .ToList();

                    // MAT
                    if (foodItems.Any())
                    {
                        column.Item().PaddingTop(5).Text("MAT:")
                            .FontSize(11)
                            .Bold()
                            .FontColor(Colors.Red.Medium);

                        foreach (var item in foodItems)
                        {
                            column.Item().Row(row =>
                            {
                                row.ConstantItem(25).Text($"{item.Quantity}x")
                                    .FontSize(12)
                                    .Bold();

                                row.RelativeItem().Text(item.MenuItem.Name)
                                    .FontSize(12);
                            });
                        }
                    }

                    // DRYCK
                    if (drinkItems.Any())
                    {
                        column.Item().PaddingTop(5).Text("DRYCK:")
                            .FontSize(11)
                            .Bold()
                            .FontColor(Colors.Blue.Medium);

                        foreach (var item in drinkItems)
                        {
                            column.Item().Row(row =>
                            {
                                row.ConstantItem(25).Text($"{item.Quantity}x")
                                    .FontSize(12)
                                    .Bold();

                                row.RelativeItem().Text(item.MenuItem.Name)
                                    .FontSize(12);
                            });
                        }
                    }
                }
                else
                {
                    column.Item().Text("Inga artiklar")
                        .FontSize(10)
                        .Italic();
                }
            });
        }

        private void ComposeSpecialRequests(IContainer container, string specialRequests)
        {
            container.Column(column =>
            {
                column.Item().PaddingTop(5).Text("? SPECIALÖNSKEMÅL:")
                    .FontSize(11)
                    .Bold()
                    .FontColor(Colors.Orange.Darken2);

                column.Item().Text(specialRequests)
                    .FontSize(10)
                    .Italic();

                column.Item().BorderBottom(1).BorderColor(Colors.Grey.Medium);
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().PaddingTop(10).AlignCenter().Text("--- SLUT PÅ BESTÄLLNING ---")
                    .FontSize(9)
                    .Italic();

                column.Item().AlignCenter().Text("RestoNation")
                    .FontSize(8);
            });
        }
    }
}
