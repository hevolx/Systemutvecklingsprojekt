using EmployeePresentation.Services.Interfaces;
using Entities.Model.Employees;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using EmployeePresentation.Helpers;
using System.IO;
using System.Linq;
using Entities.Model;
using Datalayer.Repositories.Interfaces;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att generera PDF-rapporter med statistik
    /// Följer Single Responsibility - Ansvarar endast för PDF-generering
    /// Använder korrekt arkitektur: StatisticsPDFService ? IDataLoaderService ? IStatisticsController ? StatisticsRepository
    /// </summary>
    public class StatisticsPDFService : IStatisticsPDFService
    {
        private readonly IDataLoaderService _dataLoaderService;

        public StatisticsPDFService(IDataLoaderService dataLoaderService)
        {
            _dataLoaderService = dataLoaderService;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        /// <summary>
        /// Genererar en komplett PDF-rapport med statistik
        /// </summary>
        public byte[] GenerateStatisticsReport(RestaurantManager restaurantManager, TimeFilter filter, int? year = null, int? month = null)
        {
            var restaurantId = restaurantManager.Restaurant.RestaurantId;
            var restaurantName = restaurantManager.Restaurant.Name;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Element(c => ComposeHeader(c, restaurantName, filter, year, month));
                    page.Content().Element(c => ComposeContent(c, restaurantId, filter, year, month));
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Sida ");
                        text.CurrentPageNumber();
                        text.Span(" av ");
                        text.TotalPages();
                    });
                });
            });
            document.GeneratePdfAndShow();
            return document.GeneratePdf();
        }

        /// <summary>
        /// Sparar PDF till disk och returnerar sökvägen
        /// </summary>
        public string SavePDFReport(RestaurantManager restaurantManager, TimeFilter filter, int? year = null, int? month = null)
        {
            var pdfBytes = GenerateStatisticsReport(restaurantManager, filter, year, month);
            
            var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var restoNationFolder = Path.Combine(documentsPath, "RestoNation", "Statistik");
            Directory.CreateDirectory(restoNationFolder);

            var filterName = GetFilterName(filter, year, month);
            var fileName = $"Statistik_{restaurantManager.Restaurant.RestaurantId}_{filterName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var filePath = Path.Combine(restoNationFolder, fileName);

            File.WriteAllBytes(filePath, pdfBytes);
            return filePath;
        }

        // ==================== PRIVATA HJÄLPMETODER ====================

        private void ComposeHeader(IContainer container, string restaurantName, TimeFilter filter, int? year, int? month)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("RestoNation Statistikrapport")
                        .FontSize(20)
                        .Bold()
                        .FontColor(Colors.Blue.Medium);

                    column.Item().Text(restaurantName)
                        .FontSize(16)
                        .SemiBold();

                    column.Item().Text(GetFilterDescription(filter, year, month))
                        .FontSize(12)
                        .Italic();
                });

                row.ConstantItem(100).AlignRight().Text($"Genererad: {DateTime.Now:yyyy-MM-dd HH:mm}")
                    .FontSize(9);
            });
        }

        private void ComposeContent(IContainer container, int restaurantId, TimeFilter filter, int? year, int? month)
        {
            container.PaddingVertical(1, Unit.Centimetre).Column(column =>
            {
                column.Spacing(20);

                // Bokningsstatistik
                column.Item().Element(c => ComposeBookingStatistics(c, restaurantId, filter, year, month));

                // Produktförsäljning
                column.Item().Element(c => ComposeProductSales(c, restaurantId, filter, year, month));

                // Försäljningsöversikt
                column.Item().Element(c => ComposeSalesOverview(c, restaurantId, filter, year, month));

                // Servitörsstatistik
                column.Item().Element(c => ComposeWaiterStatistics(c, restaurantId, filter, year, month));
            });
        }

        private void ComposeBookingStatistics(IContainer container, int restaurantId, TimeFilter filter, int? year, int? month)
        {
			// Konvertera TimeFilter till DateOnly range
			var dateRange = TimeFilterHelper.GetDateRangeFromFilter(filter, year, month);
			
			var totalBookings = _dataLoaderService.GetTotalBookings(restaurantId, dateRange.StartDate, dateRange.EndDate);
			var bookingsPerEmployee = _dataLoaderService.GetBookingsPerEmployee(restaurantId, dateRange.StartDate, dateRange.EndDate);
			
			// Konvertera EmployeeId till FullName
			var bookingsPerStaff = new Dictionary<string, int>();
			foreach (var kvp in bookingsPerEmployee)
			{
				var employee = _dataLoaderService.GetEmployeeStandardRestaurant(kvp.Key);
				if (employee != null)
				{
					bookingsPerStaff[employee.FullName] = kvp.Value;
				}
			}

			container.Column(column =>
			{
				column.Item().Text("Bokningsstatistik").FontSize(16).Bold().FontColor(Colors.Blue.Medium);
				column.Item().PaddingTop(10).Text($"Totalt antal bokningar: {totalBookings}").Bold();

				if (bookingsPerStaff.Any())
				{
					column.Item().PaddingTop(10).Table(table =>
					{
						table.ColumnsDefinition(columns =>
						{
							columns.RelativeColumn(3);
							columns.RelativeColumn(1);
						});

						// Header
						table.Header(header =>
						{
							header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Personal").Bold();
							header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Antal bokningar").Bold();
						});

						// Rows
						foreach (var staff in bookingsPerStaff.OrderByDescending(x => x.Value).Take(10))
						{
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(staff.Key);
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(staff.Value.ToString());
						}
					});
				}
			});
		}

        private void ComposeProductSales(IContainer container, int restaurantId, TimeFilter filter, int? year, int? month)
		{
			// Konvertera TimeFilter till DateOnly range
			var dateRange = TimeFilterHelper.GetDateRangeFromFilter(filter, year, month);
			
			// Hämta top food items (kombinera Middag och Lunch)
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

			container.Column(column =>
			{
				column.Item().PageBreak();
				column.Item().Text("Produktförsäljning").FontSize(16).Bold().FontColor(Colors.Blue.Medium);

				// Mat
				if (topFood.Any())
				{
					column.Item().PaddingTop(15).Text("Mest sålda maträtter").FontSize(14).SemiBold();
					column.Item().PaddingTop(5).Table(table =>
					{
						table.ColumnsDefinition(columns =>
						{
							columns.RelativeColumn(3);
							columns.RelativeColumn(1);
							columns.RelativeColumn(1);
							columns.RelativeColumn(1);
							columns.RelativeColumn(1);
						});

						table.Header(header =>
						{
							header.Cell().Background(Colors.Green.Lighten3).Padding(5).Text("Maträtt").Bold();
							header.Cell().Background(Colors.Green.Lighten3).Padding(5).AlignRight().Text("Antal").Bold();
							header.Cell().Background(Colors.Green.Lighten3).Padding(5).AlignRight().Text("Pris/st").Bold();
							header.Cell().Background(Colors.Green.Lighten3).Padding(5).AlignRight().Text("Total").Bold();
							header.Cell().Background(Colors.Green.Lighten3).Padding(5).AlignRight().Text("Moms").Bold();
						});

						foreach (var item in topFood)
						{
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.ItemName);
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(item.SoldCount.ToString());
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{item.PricePerUnit:F2} kr");
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{item.SoldCount * item.PricePerUnit:F2} kr").Bold();
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{item.SoldCount * item.VATPerUnit:F2} kr");
						}
					});
				}

				// Alkoholdrycker
				if (topAlcoholic.Any())
				{
					column.Item().PaddingTop(15).Text("Mest sålda alkoholdrycker").FontSize(14).SemiBold();
					column.Item().PaddingTop(5).Table(table =>
					{
						table.ColumnsDefinition(columns =>
						{
							columns.RelativeColumn(3);
							columns.RelativeColumn(1);
							columns.RelativeColumn(1);
							columns.RelativeColumn(1);
							columns.RelativeColumn(1);
						});

						table.Header(header =>
						{
							header.Cell().Background(Colors.Red.Lighten3).Padding(5).Text("Dryck").Bold();
							header.Cell().Background(Colors.Red.Lighten3).Padding(5).AlignRight().Text("Antal").Bold();
							header.Cell().Background(Colors.Red.Lighten3).Padding(5).AlignRight().Text("Pris/st").Bold();
							header.Cell().Background(Colors.Red.Lighten3).Padding(5).AlignRight().Text("Total").Bold();
							header.Cell().Background(Colors.Red.Lighten3).Padding(5).AlignRight().Text("Moms").Bold();
						});

						foreach (var item in topAlcoholic)
						{
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.ItemName);
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(item.SoldCount.ToString());
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{item.PricePerUnit:F2} kr");
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{item.SoldCount * item.PricePerUnit:F2} kr").Bold();
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{item.SoldCount * item.VATPerUnit:F2} kr");
						}
					});
				}

				// Alkoholfria drycker
				if (topNonAlcoholic.Any())
				{
					column.Item().PaddingTop(15).Text("Mest sålda alkoholfria drycker").FontSize(14).SemiBold();
					column.Item().PaddingTop(5).Table(table =>
					{
						table.ColumnsDefinition(columns =>
						{
							columns.RelativeColumn(3);
							columns.RelativeColumn(1);
							columns.RelativeColumn(1);
							columns.RelativeColumn(1);
							columns.RelativeColumn(1);
						});

						table.Header(header =>
						{
							header.Cell().Background(Colors.Blue.Lighten3).Padding(5).Text("Dryck").Bold();
							header.Cell().Background(Colors.Blue.Lighten3).Padding(5).AlignRight().Text("Antal").Bold();
							header.Cell().Background(Colors.Blue.Lighten3).Padding(5).AlignRight().Text("Pris/st").Bold();
							header.Cell().Background(Colors.Blue.Lighten3).Padding(5).AlignRight().Text("Total").Bold();
							header.Cell().Background(Colors.Blue.Lighten3).Padding(5).AlignRight().Text("Moms").Bold();
						});

						foreach (var item in topNonAlcoholic)
						{
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.ItemName);
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(item.SoldCount.ToString());
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{item.PricePerUnit:F2} kr");
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{item.SoldCount * item.PricePerUnit:F2} kr").Bold();
							table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{item.SoldCount * item.VATPerUnit:F2} kr");
						}
					});
				}
			});
		}

        private void ComposeSalesOverview(IContainer container, int restaurantId, TimeFilter filter, int? year, int? month)
        {
            // Konvertera TimeFilter till DateOnly range
            var dateRange = TimeFilterHelper.GetDateRangeFromFilter(filter, year, month);
            
            var salesPerDay = _dataLoaderService.GetTotalSalesAmountPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate);
            var totalSales = salesPerDay.Values.Sum();

            container.Column(column =>
            {
                column.Item().PageBreak();
                column.Item().Text("Försäljningsöversikt").FontSize(16).Bold().FontColor(Colors.Blue.Medium);
                column.Item().PaddingTop(10).Text($"Total försäljning: {totalSales:N2} kr")
                    .FontSize(14)
                    .Bold()
                    .FontColor(Colors.Green.Medium);

                if (salesPerDay.Any())
                {
                    column.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Datum").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Försäljning (SEK)").Bold();
                        });

                        foreach (var sale in salesPerDay.OrderBy(x => x.Key).Take(31))
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(sale.Key.ToString("yyyy-MM-dd"));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{sale.Value:N2} kr");
                        }
                    });
                }
            });
        }

        private void ComposeWaiterStatistics(IContainer container, int restaurantId, TimeFilter filter, int? year, int? month)
        {
			// Konvertera TimeFilter till DateOnly range
			var dateRange = TimeFilterHelper.GetDateRangeFromFilter(filter, year, month);
			
			// Hämta både försäljning och dricks per servitör
			var waiterSalesAndTips = _dataLoaderService.GetSalesAndTipsPerWaiter(restaurantId, dateRange.StartDate, dateRange.EndDate);

			if (!waiterSalesAndTips.Any()) return;

			container.Column(column =>
			{
				column.Item().PageBreak();
				column.Item().Text("Försäljning och dricks per servitör").FontSize(16).Bold().FontColor(Colors.Blue.Medium);

				column.Item().PaddingTop(10).Table(table =>
				{
					table.ColumnsDefinition(columns =>
					{
						columns.RelativeColumn(2f);
						columns.RelativeColumn(1.5f);
						columns.RelativeColumn(1f);
						columns.RelativeColumn(1.5f);
					});

					table.Header(header =>
					{
						header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Servitör").Bold();
						header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Försäljning (SEK)").Bold();
						header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Dricks (SEK)").Bold();
						header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Totalt (SEK)").Bold();
					});

					foreach (var waiter in waiterSalesAndTips.OrderByDescending(x => x.Value.TotalSales + x.Value.TotalTips))
					{
						var total = waiter.Value.TotalSales + waiter.Value.TotalTips;
						table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(waiter.Key);
						table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{waiter.Value.TotalSales:N2} kr");
						table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{waiter.Value.TotalTips:N2} kr").FontColor(Colors.Green.Medium);
						table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{total:N2} kr").Bold();
					}
				});
			});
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
