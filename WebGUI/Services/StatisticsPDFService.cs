using Datalayer.Repositories.Interfaces;
using EmployeePresentation.Helpers;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using System.Net;
using System.Text;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Webbversion av EmployeePresentation/Services/StatisticsPDFService.cs. Samma innehåll och
    /// layout (A4, 2 cm marginal, samma tabeller, färger och sidbrytningar) men byggd som HTML,
    /// eftersom QuestPDF inte kan köras i WebAssembly. Rapporten visas i webbläsarens
    /// utskriftsdialog, där den kan sparas som PDF (motsvarar GeneratePdfAndShow).
    /// </summary>
    public class StatisticsPDFService : IStatisticsPDFService
    {
        private readonly IDataLoaderService _dataLoaderService;

        // QuestPDF:s färger (Colors.*) som används i originalet
        private const string BlueMedium = "#2196F3";
        private const string GreenMedium = "#4CAF50";
        private const string GreyLighten2 = "#E0E0E0";
        private const string GreyLighten3 = "#EEEEEE";
        private const string GreenLighten3 = "#A5D6A7";
        private const string RedLighten3 = "#EF9A9A";
        private const string BlueLighten3 = "#90CAF9";

        public StatisticsPDFService(IDataLoaderService dataLoaderService)
        {
            _dataLoaderService = dataLoaderService;
        }

        public byte[] GenerateStatisticsReport(RestaurantManager restaurantManager, TimeFilter filter, int? year = null, int? month = null)
        {
            var html = BuildHtml(restaurantManager, filter, year, month);
            WebGUI.Services.Browser.Print(html);
            return Encoding.UTF8.GetBytes(html);
        }

        public string SavePDFReport(RestaurantManager restaurantManager, TimeFilter filter, int? year = null, int? month = null)
        {
            var bytes = GenerateStatisticsReport(restaurantManager, filter, year, month);

            var restoNationFolder = Path.Combine(WebGUI.Services.WebPaths.Documents, "RestoNation", "Statistik");
            Directory.CreateDirectory(restoNationFolder);

            var filterName = GetFilterName(filter, year, month);
            var fileName = $"Statistik_{restaurantManager.Restaurant.RestaurantId}_{filterName}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
            var filePath = Path.Combine(restoNationFolder, fileName);

            File.WriteAllBytes(filePath, bytes);
            return filePath;
        }

        private static string E(string? text) => WebUtility.HtmlEncode(text ?? string.Empty);

        private string BuildHtml(RestaurantManager restaurantManager, TimeFilter filter, int? year, int? month)
        {
            var restaurantId = restaurantManager.Restaurant.RestaurantId;
            var restaurantName = restaurantManager.Restaurant.Name;

            var sb = new StringBuilder();
            sb.Append($$"""
<!DOCTYPE html>
<html lang="sv"><head><meta charset="utf-8"><title>Statistikrapport</title>
<style>
  @page { size: A4; margin: 2cm; @bottom-center { content: "Sida " counter(page) " av " counter(pages); font: 11pt Lato, "Open Sans", Arial, sans-serif; } }
  html, body { margin: 0; background: #fff; }
  body { font-family: Lato, "Open Sans", Arial, sans-serif; font-size: 11pt; color: #000; }
  .b { font-weight: 700; } .sb { font-weight: 600; } .i { font-style: italic; }
  .header { display: flex; align-items: flex-start; }
  .header .left { flex: 1; }
  .header .right { width: 100pt; text-align: right; font-size: 9pt; }
  .content { padding: 1cm 0; }
  .content > section + section { margin-top: 20pt; }
  .h { font-size: 16pt; font-weight: 700; color: {{BlueMedium}}; }
  .sub { font-size: 14pt; font-weight: 600; padding-top: 15pt; }
  table { width: 100%; border-collapse: collapse; margin-top: 5pt; }
  th, td { padding: 5pt; text-align: left; font-size: 11pt; }
  th { font-weight: 700; }
  td { border-bottom: 1pt solid {{GreyLighten2}}; }
  .r { text-align: right; }
  .pb { break-before: page; }
</style></head><body>
""");

            // Header
            sb.Append("<div class=\"header\"><div class=\"left\">");
            sb.Append($"<div class=\"b\" style=\"font-size:20pt;color:{BlueMedium}\">RestoNation Statistikrapport</div>");
            sb.Append($"<div class=\"sb\" style=\"font-size:16pt\">{E(restaurantName)}</div>");
            sb.Append($"<div class=\"i\" style=\"font-size:12pt\">{E(GetFilterDescription(filter, year, month))}</div>");
            sb.Append($"</div><div class=\"right\">Genererad: {DateTime.Now:yyyy-MM-dd HH:mm}</div></div>");

            sb.Append("<div class=\"content\">");
            ComposeBookingStatistics(sb, restaurantId, filter, year, month);
            ComposeProductSales(sb, restaurantId, filter, year, month);
            ComposeSalesOverview(sb, restaurantId, filter, year, month);
            ComposeWaiterStatistics(sb, restaurantId, filter, year, month);
            sb.Append("</div></body></html>");
            return sb.ToString();
        }

        private void ComposeBookingStatistics(StringBuilder sb, int restaurantId, TimeFilter filter, int? year, int? month)
        {
            var dateRange = TimeFilterHelper.GetDateRangeFromFilter(filter, year, month);

            var totalBookings = _dataLoaderService.GetTotalBookings(restaurantId, dateRange.StartDate, dateRange.EndDate);
            var bookingsPerEmployee = _dataLoaderService.GetBookingsPerEmployee(restaurantId, dateRange.StartDate, dateRange.EndDate);

            var bookingsPerStaff = new Dictionary<string, int>();
            foreach (var kvp in bookingsPerEmployee)
            {
                var employee = _dataLoaderService.GetEmployeeStandardRestaurant(kvp.Key);
                if (employee != null)
                {
                    bookingsPerStaff[employee.FullName] = kvp.Value;
                }
            }

            sb.Append("<section>");
            sb.Append("<div class=\"h\">Bokningsstatistik</div>");
            sb.Append($"<div class=\"b\" style=\"padding-top:10pt\">Totalt antal bokningar: {totalBookings}</div>");

            if (bookingsPerStaff.Any())
            {
                sb.Append($"<table style=\"margin-top:10pt\"><colgroup><col style=\"width:75%\"><col style=\"width:25%\"></colgroup>");
                sb.Append($"<thead><tr style=\"background:{GreyLighten3}\"><th>Personal</th><th class=\"r\">Antal bokningar</th></tr></thead><tbody>");
                foreach (var staff in bookingsPerStaff.OrderByDescending(x => x.Value).Take(10))
                {
                    sb.Append($"<tr><td>{E(staff.Key)}</td><td class=\"r\">{staff.Value}</td></tr>");
                }
                sb.Append("</tbody></table>");
            }
            sb.Append("</section>");
        }

        private void ComposeProductSales(StringBuilder sb, int restaurantId, TimeFilter filter, int? year, int? month)
        {
            var dateRange = TimeFilterHelper.GetDateRangeFromFilter(filter, year, month);

            var topFoodMiddag = _dataLoaderService.GetDetailedMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Middag,
                dateRange.StartDate, dateRange.EndDate, 5, true);
            var topFoodLunch = _dataLoaderService.GetDetailedMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Lunch,
                dateRange.StartDate, dateRange.EndDate, 5, true);

            var topFood = topFoodMiddag.Concat(topFoodLunch)
                .GroupBy(x => x.ItemName)
                .Select(g => new MenuItemDetailedStatistic
                {
                    ItemName = g.Key,
                    SoldCount = g.Sum(x => x.SoldCount),
                    PricePerUnit = g.First().PricePerUnit,
                    VATPerUnit = g.First().VATPerUnit
                })
                .OrderByDescending(x => x.SoldCount)
                .Take(5)
                .ToList();

            var topAlcoholic = _dataLoaderService.GetDetailedDrinkItemsByAlcoholType(
                restaurantId, true, dateRange.StartDate, dateRange.EndDate, 5, true);
            var topNonAlcoholic = _dataLoaderService.GetDetailedDrinkItemsByAlcoholType(
                restaurantId, false, dateRange.StartDate, dateRange.EndDate, 5, true);

            sb.Append("<section class=\"pb\">");
            sb.Append("<div class=\"h\">Produktförsäljning</div>");

            if (topFood.Any())
                ProductTable(sb, "Mest sålda maträtter", "Maträtt", GreenLighten3, topFood);
            if (topAlcoholic.Any())
                ProductTable(sb, "Mest sålda alkoholdrycker", "Dryck", RedLighten3, topAlcoholic);
            if (topNonAlcoholic.Any())
                ProductTable(sb, "Mest sålda alkoholfria drycker", "Dryck", BlueLighten3, topNonAlcoholic);

            sb.Append("</section>");
        }

        private static void ProductTable(StringBuilder sb, string title, string firstHeader, string headerColor, IEnumerable<MenuItemDetailedStatistic> items)
        {
            sb.Append($"<div class=\"sub\">{E(title)}</div>");
            sb.Append("<table><colgroup><col style=\"width:42.86%\"><col style=\"width:14.28%\"><col style=\"width:14.28%\"><col style=\"width:14.28%\"><col style=\"width:14.28%\"></colgroup>");
            sb.Append($"<thead><tr style=\"background:{headerColor}\"><th>{E(firstHeader)}</th><th class=\"r\">Antal</th><th class=\"r\">Pris/st</th><th class=\"r\">Total</th><th class=\"r\">Moms</th></tr></thead><tbody>");
            foreach (var item in items)
            {
                sb.Append("<tr>");
                sb.Append($"<td>{E(item.ItemName)}</td>");
                sb.Append($"<td class=\"r\">{item.SoldCount}</td>");
                sb.Append($"<td class=\"r\">{item.PricePerUnit:F2} kr</td>");
                sb.Append($"<td class=\"r b\">{item.SoldCount * item.PricePerUnit:F2} kr</td>");
                sb.Append($"<td class=\"r\">{item.SoldCount * item.VATPerUnit:F2} kr</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table>");
        }

        private void ComposeSalesOverview(StringBuilder sb, int restaurantId, TimeFilter filter, int? year, int? month)
        {
            var dateRange = TimeFilterHelper.GetDateRangeFromFilter(filter, year, month);

            var salesPerDay = _dataLoaderService.GetTotalSalesAmountPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate);
            var totalSales = salesPerDay.Values.Sum();

            sb.Append("<section class=\"pb\">");
            sb.Append("<div class=\"h\">Försäljningsöversikt</div>");
            sb.Append($"<div class=\"b\" style=\"padding-top:10pt;font-size:14pt;color:{GreenMedium}\">Total försäljning: {totalSales:N2} kr</div>");

            if (salesPerDay.Any())
            {
                sb.Append("<table style=\"margin-top:10pt\"><colgroup><col style=\"width:66.67%\"><col style=\"width:33.33%\"></colgroup>");
                sb.Append($"<thead><tr style=\"background:{GreyLighten3}\"><th>Datum</th><th class=\"r\">Försäljning (SEK)</th></tr></thead><tbody>");
                foreach (var sale in salesPerDay.OrderBy(x => x.Key).Take(31))
                {
                    sb.Append($"<tr><td>{sale.Key:yyyy-MM-dd}</td><td class=\"r\">{sale.Value:N2} kr</td></tr>");
                }
                sb.Append("</tbody></table>");
            }
            sb.Append("</section>");
        }

        private void ComposeWaiterStatistics(StringBuilder sb, int restaurantId, TimeFilter filter, int? year, int? month)
        {
            var dateRange = TimeFilterHelper.GetDateRangeFromFilter(filter, year, month);

            var waiterSalesAndTips = _dataLoaderService.GetSalesAndTipsPerWaiter(restaurantId, dateRange.StartDate, dateRange.EndDate);

            if (!waiterSalesAndTips.Any()) return;

            sb.Append("<section class=\"pb\">");
            sb.Append("<div class=\"h\">Försäljning och dricks per servitör</div>");
            sb.Append("<table style=\"margin-top:10pt\"><colgroup><col style=\"width:33.33%\"><col style=\"width:25%\"><col style=\"width:16.67%\"><col style=\"width:25%\"></colgroup>");
            sb.Append($"<thead><tr style=\"background:{GreyLighten3}\"><th>Servitör</th><th class=\"r\">Försäljning (SEK)</th><th class=\"r\">Dricks (SEK)</th><th class=\"r\">Totalt (SEK)</th></tr></thead><tbody>");
            foreach (var waiter in waiterSalesAndTips.OrderByDescending(x => x.Value.TotalSales + x.Value.TotalTips))
            {
                var total = waiter.Value.TotalSales + waiter.Value.TotalTips;
                sb.Append("<tr>");
                sb.Append($"<td>{E(waiter.Key)}</td>");
                sb.Append($"<td class=\"r\">{waiter.Value.TotalSales:N2} kr</td>");
                sb.Append($"<td class=\"r\" style=\"color:{GreenMedium}\">{waiter.Value.TotalTips:N2} kr</td>");
                sb.Append($"<td class=\"r b\">{total:N2} kr</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table></section>");
        }

        private string GetFilterDescription(TimeFilter filter, int? year, int? month)
        {
            return filter switch
            {
                TimeFilter.Today => $"Dagens statistik - {DateTime.Today:yyyy-MM-dd}",
                TimeFilter.ThisWeek => "Denna veckan",
                TimeFilter.ThisMonth => "Denna månaden",
                TimeFilter.SpecificMonth when year.HasValue && month.HasValue =>
                    $"{GetMonthName(month.Value)} {year.Value}",
                _ => "Okänd period"
            };
        }

        private string GetFilterName(TimeFilter filter, int? year, int? month)
        {
            return filter switch
            {
                TimeFilter.Today => $"Idag_{DateTime.Today:yyyyMMdd}",
                TimeFilter.ThisWeek => $"Vecka_{DateTime.Today:yyyyMMdd}",
                TimeFilter.ThisMonth => $"Manad_{DateTime.Today:yyyyMM}",
                TimeFilter.SpecificMonth when year.HasValue && month.HasValue =>
                    $"Manad_{year}{month:D2}",
                _ => "Okand"
            };
        }

        private string GetMonthName(int month)
        {
            return month switch
            {
                1 => "Januari", 2 => "Februari", 3 => "Mars", 4 => "April",
                5 => "Maj", 6 => "Juni", 7 => "Juli", 8 => "Augusti",
                9 => "September", 10 => "Oktober", 11 => "November", 12 => "December",
                _ => ""
            };
        }
    }
}
