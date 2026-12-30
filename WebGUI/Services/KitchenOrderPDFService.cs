using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using System.Net;
using System.Text;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Webbversion av EmployeePresentation/Services/KitchenOrderPDFService.cs. QuestPDF kräver ett
    /// native-bibliotek som inte finns i WebAssembly, så bongen byggs som HTML med samma layout
    /// (80 mm kvittorulle, samma rubriker, storlekar och färger) och skrivs ut via webbläsaren.
    /// </summary>
    public class KitchenOrderPDFService : IKitchenOrderPDFService
    {
        public byte[] GenerateKitchenOrder(Order order, Booking booking)
        {
            return Encoding.UTF8.GetBytes(BuildHtml(order, booking));
        }

        /// <summary>
        /// Sparar bongen i webbläsarens filsystem och returnerar sökvägen. OrderViewModel
        /// "öppnar" sedan filen, vilket i webbversionen visar utskriftsdialogen (se Shims/Process.cs).
        /// </summary>
        public string SaveKitchenOrderPDF(Order order, Booking booking)
        {
            var bytes = GenerateKitchenOrder(order, booking);

            var bongsFolder = Path.Combine(WebGUI.Services.WebPaths.Documents, "RestoNation", "Bongar");
            Directory.CreateDirectory(bongsFolder);

            var tableInfo = booking.Type == Booking.BookingType.Takeaway
                ? "Takeaway"
                : $"Bord{booking.Table?.TableNumber ?? 0}";

            var fileName = $"Bong_{tableInfo}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
            var filePath = Path.Combine(bongsFolder, fileName);

            File.WriteAllBytes(filePath, bytes);
            return filePath;
        }

        private static string E(string? text) => WebUtility.HtmlEncode(text ?? string.Empty);

        private static string BuildHtml(Order order, Booking booking)
        {
            var sb = new StringBuilder();
            sb.Append("""
<!DOCTYPE html>
<html lang="sv"><head><meta charset="utf-8"><title>Köksorder</title>
<style>
  @page { size: 80mm 297mm; margin: 5mm; }
  html, body { margin: 0; background: #fff; }
  body { width: 70mm; font-family: Lato, "Open Sans", Arial, sans-serif; font-size: 10pt; color: #000; }
  .col > * + * { margin-top: 5pt; }
  .c { text-align: center; }
  .b { font-weight: 700; } .sb { font-weight: 600; } .i { font-style: italic; }
  .row { display: flex; } .qty { width: 25pt; flex-shrink: 0; font-weight: 700; font-size: 12pt; } .name { font-size: 12pt; }
  .div2 { border-bottom: 2pt solid #000; } .div1 { border-bottom: 1pt solid #9E9E9E; }
  .hdr div { margin: 0; }
</style></head><body><div class="col">
""");

            // Header
            sb.Append("<div class=\"hdr\">");
            sb.Append("<div class=\"c b\" style=\"font-size:16pt\">KÖKSORDER</div>");
            if (booking.Restaurant != null)
                sb.Append($"<div class=\"c sb\" style=\"font-size:12pt\">{E(booking.Restaurant.Name)}</div>");
            sb.Append("<div style=\"height:5pt\"></div>");
            var tableInfo = booking.Type == Booking.BookingType.Takeaway ? "TAKEAWAY" : $"BORD {booking.Table?.TableNumber ?? 0}";
            sb.Append($"<div class=\"c b\" style=\"font-size:20pt;color:#D32F2F\">{E(tableInfo)}</div>");
            if (booking.Type != Booking.BookingType.Takeaway)
                sb.Append($"<div class=\"c\" style=\"font-size:11pt\">Gäster: {booking.NumberOfGuests}</div>");
            sb.Append($"<div class=\"c\" style=\"font-size:9pt\">{DateTime.Now:yyyy-MM-dd HH:mm:ss}</div>");
            if (booking.Employee != null)
                sb.Append($"<div class=\"c\" style=\"font-size:9pt\">Servitör: {E(booking.Employee.FirstName)}</div>");
            sb.Append("</div>");

            sb.Append("<div class=\"div2\"></div>");

            // Orderitems
            sb.Append("<div>");
            sb.Append("<div class=\"b\" style=\"font-size:12pt;padding-top:5pt\">BESTÄLLNING:</div>");
            if (order.OrderItems != null && order.OrderItems.Any())
            {
                var foodItems = order.OrderItems
                    .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Middag ||
                                 oi.MenuItem.Category == MenuItem.MenuItemCategory.Lunch)
                    .ToList();

                var drinkItems = order.OrderItems
                    .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Dryck ||
                                 oi.MenuItem.Category == MenuItem.MenuItemCategory.Alkoholdryck)
                    .ToList();

                if (foodItems.Any())
                {
                    sb.Append("<div class=\"b\" style=\"font-size:11pt;padding-top:5pt;color:#F44336\">MAT:</div>");
                    foreach (var item in foodItems)
                        sb.Append($"<div class=\"row\"><span class=\"qty\">{item.Quantity}x</span><span class=\"name\">{E(item.MenuItem.Name)}</span></div>");
                }

                if (drinkItems.Any())
                {
                    sb.Append("<div class=\"b\" style=\"font-size:11pt;padding-top:5pt;color:#2196F3\">DRYCK:</div>");
                    foreach (var item in drinkItems)
                        sb.Append($"<div class=\"row\"><span class=\"qty\">{item.Quantity}x</span><span class=\"name\">{E(item.MenuItem.Name)}</span></div>");
                }
            }
            else
            {
                sb.Append("<div class=\"i\" style=\"font-size:10pt\">Inga artiklar</div>");
            }
            sb.Append("</div>");

            sb.Append("<div class=\"div1\"></div>");

            // Specialönskemål
            if (!string.IsNullOrWhiteSpace(booking.SpecialRequests))
            {
                sb.Append("<div>");
                sb.Append("<div class=\"b\" style=\"font-size:11pt;padding-top:5pt;color:#F57C00\">? SPECIALÖNSKEMÅL:</div>");
                sb.Append($"<div class=\"i\" style=\"font-size:10pt;white-space:pre-line\">{E(booking.SpecialRequests)}</div>");
                sb.Append("<div class=\"div1\"></div>");
                sb.Append("</div>");
            }

            // Footer
            sb.Append("<div>");
            sb.Append("<div class=\"c i\" style=\"font-size:9pt;padding-top:10pt\">--- SLUT PÅ BESTÄLLNING ---</div>");
            sb.Append("<div class=\"c\" style=\"font-size:8pt\">RestoNation</div>");
            sb.Append("</div>");

            sb.Append("</div></body></html>");
            return sb.ToString();
        }
    }
}
