using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Entities.Model.Employees;
using EmployeePresentation.Services;
using OxyPlot;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.Helpers;
using Entities.Model;

namespace EmployeePresentation.ViewModel.RestaurantManagerViewModels
{
	/// <summary>
	/// ViewModel för att hantera statistikdata för bokningar
	/// Refaktorerad enligt GRASP & SOLID - Delegerar diagram-skapande till ChartBuilderService
	/// Använder IDataLoaderService enligt Layered Architecture
	/// </summary>
	public partial class StatisticsViewModel : NavigationViewModel
	{
		private readonly IDataLoaderService _dataLoaderService;
		private readonly IChartBuilderService _chartBuilder;

		// ==================== PROPERTIES ====================

		[ObservableProperty]
		private ObservableCollection<StaffBookingStatistic> staffBookings = new ObservableCollection<StaffBookingStatistic>();

		[ObservableProperty]
		private int totalBookings;

		[ObservableProperty]
		private string restaurantName = string.Empty;

		[ObservableProperty]
		private TimeFilter selectedFilter = TimeFilter.Today;

		[ObservableProperty]
		private string filterDescription = "Dagens statistik";

		[ObservableProperty]
		private ObservableCollection<MonthOption> availableMonths = new ObservableCollection<MonthOption>();

		[ObservableProperty]
		private MonthOption? selectedMonth;

		[ObservableProperty]
		private ObservableCollection<MenuItemStatistic> topFoodItems = new ObservableCollection<MenuItemStatistic>();

		[ObservableProperty]
		private ObservableCollection<MenuItemStatistic> bottomFoodItems = new ObservableCollection<MenuItemStatistic>();

		[ObservableProperty]
		private ObservableCollection<MenuItemStatistic> topDrinkItems = new ObservableCollection<MenuItemStatistic>();

		[ObservableProperty]
		private ObservableCollection<MenuItemStatistic> bottomDrinkItems = new ObservableCollection<MenuItemStatistic>();

		[ObservableProperty]
		private ObservableCollection<MenuItemStatistic> topNonAlcoholicDrinkItems = new ObservableCollection<MenuItemStatistic>();

		[ObservableProperty]
		private ObservableCollection<MenuItemStatistic> bottomNonAlcoholicDrinkItems = new ObservableCollection<MenuItemStatistic>();

		[ObservableProperty]
		private ObservableCollection<MenuItemStatistic> topAlcoholicDrinkItems = new ObservableCollection<MenuItemStatistic>();

		[ObservableProperty]
		private ObservableCollection<MenuItemStatistic> bottomAlcoholicDrinkItems = new ObservableCollection<MenuItemStatistic>();

		[ObservableProperty]
		private ObservableCollection<WaiterSalesStatistic> waiterSales = new ObservableCollection<WaiterSalesStatistic>();

		[ObservableProperty]
		private ObservableCollection<WaiterSalesAndTipsStatistic> waiterSalesAndTips = new ObservableCollection<WaiterSalesAndTipsStatistic>();

		[ObservableProperty]
		private PlotModel? chartModel;

		[ObservableProperty]
		private PlotModel? salesOverviewChartModel;

		[ObservableProperty]
		private PlotModel? productSalesChartModel;

		[ObservableProperty]
		private PlotModel? bookingStatsChartModel;

		[ObservableProperty]
		private PlotModel? occupancyChartModel;

		[ObservableProperty]
		private bool showBookings = true;

		[ObservableProperty]
		private bool showFoodSales = false;

		[ObservableProperty]
		private bool showDrinkSales = false;

		[ObservableProperty]
		private bool showFood = true;

		[ObservableProperty]
		private bool showAlcoholic = false;

		[ObservableProperty]
		private bool showNonAlcoholic = false;

		[ObservableProperty]
		private bool showGuests = false;

		[ObservableProperty]
		private bool showTables = false;

		[ObservableProperty]
		private bool showBookingsOccupancy = true;

		private RestaurantManager? _currentRestaurantManager;

		// ==================== CONSTRUCTOR ====================

		public StatisticsViewModel(
			INavigationService navigationService,
			IDataLoaderService dataLoaderService,
			IChartBuilderService chartBuilder)
			: base(navigationService)
		{
			_dataLoaderService = dataLoaderService;
			_chartBuilder = chartBuilder;
			PopulateAvailableMonths();
		}

		// ==================== INITIALIZATION ====================

		private void PopulateAvailableMonths()
		{
			var today = DateTime.Today;
			for (int i = 0; i < 12; i++)
			{
				var date = today.AddMonths(-i);
				this.availableMonths.Add(new MonthOption
				{
					Year = date.Year,
					Month = date.Month,
					DisplayName = $"{GetMonthName(date.Month)} {date.Year}",
					FilterType = TimeFilter.SpecificMonth
				});
			}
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

		public void LoadStatistics(RestaurantManager restaurantManager)
		{
			if (restaurantManager?.Restaurant == null) return;

			_currentRestaurantManager = restaurantManager;
			this.restaurantName = restaurantManager.Restaurant.Name;
			this.selectedFilter = TimeFilter.Today;
			this.selectedMonth = null;

			RefreshStatistics();
		}

		// ==================== REFRESH LOGIC ====================

		private void RefreshStatistics()
		{
			if (_currentRestaurantManager?.Restaurant == null) return;

			var restaurantId = _currentRestaurantManager.Restaurant.RestaurantId;
			var dateRange = TimeFilterHelper.GetDateRangeFromFilter(
				this.selectedFilter, 
				this.selectedMonth?.Year, 
				this.selectedMonth?.Month);

			// Uppdatera bokningsstatistik
			TotalBookings = _dataLoaderService.GetTotalBookings(restaurantId, dateRange.StartDate, dateRange.EndDate);

			var bookingsPerEmployee = _dataLoaderService.GetBookingsPerEmployee(restaurantId, dateRange.StartDate, dateRange.EndDate);
			
			// Konvertera EmployeeId till FullName
			this.staffBookings.Clear();
			foreach (var kvp in bookingsPerEmployee.OrderByDescending(x => x.Value))
			{
				var employee = _dataLoaderService.GetEmployeeStandardRestaurant(kvp.Key);
				if (employee != null)
				{
					this.staffBookings.Add(new StaffBookingStatistic
					{
						StaffName = employee.FullName,
						BookingCount = kvp.Value
					});
				}
			}

			// Uppdatera diagram
			UpdateAllCharts(restaurantId, dateRange);

			// Uppdatera statistiktabeller
			UpdateStatisticsTables(restaurantId, dateRange);

			UpdateFilterDescription();
		}

		private void UpdateStatisticsTables(int restaurantId, (DateOnly? StartDate, DateOnly? EndDate) dateRange)
		{
			// Maträtter - UPPDATERAD MED PRIS & MOMS
			UpdateDetailedCollection(
				this.topFoodItems, 
				_dataLoaderService.GetDetailedMenuItemsByCategory(
					restaurantId, MenuItem.MenuItemCategory.Middag, dateRange.StartDate, dateRange.EndDate, 5, true)
					.Concat(_dataLoaderService.GetDetailedMenuItemsByCategory(
						restaurantId, MenuItem.MenuItemCategory.Lunch, dateRange.StartDate, dateRange.EndDate, 5, true))
					.GroupBy(x => x.ItemName)
					.Select(g => new Datalayer.Repositories.Interfaces.MenuItemDetailedStatistic
					{
						ItemName = g.Key,
						SoldCount = g.Sum(x => x.SoldCount),
						PricePerUnit = g.First().PricePerUnit,
						VATPerUnit = g.First().VATPerUnit
					})
					.OrderByDescending(x => x.SoldCount)
					.Take(5)
					.ToList());

			UpdateDetailedCollection(
				this.bottomFoodItems, 
				_dataLoaderService.GetDetailedMenuItemsByCategory(
					restaurantId, MenuItem.MenuItemCategory.Middag, dateRange.StartDate, dateRange.EndDate, int.MaxValue, false)
					.Concat(_dataLoaderService.GetDetailedMenuItemsByCategory(
						restaurantId, MenuItem.MenuItemCategory.Lunch, dateRange.StartDate, dateRange.EndDate, int.MaxValue, false))
					.GroupBy(x => x.ItemName)
					.Select(g => new Datalayer.Repositories.Interfaces.MenuItemDetailedStatistic
					{
						ItemName = g.Key,
						SoldCount = g.Sum(x => x.SoldCount),
						PricePerUnit = g.First().PricePerUnit,
						VATPerUnit = g.First().VATPerUnit
					})
					.OrderBy(x => x.SoldCount)
					.Take(5)
					.ToList());

			// Drycker
			UpdateCollection(this.topDrinkItems, _dataLoaderService.GetDrinkItemsByAlcoholType(
				restaurantId, false, dateRange.StartDate, dateRange.EndDate, 5, true));
			UpdateCollection(this.bottomDrinkItems, _dataLoaderService.GetDrinkItemsByAlcoholType(
				restaurantId, false, dateRange.StartDate, dateRange.EndDate, 5, false));

			// Alkoholfria drycker
			UpdateDetailedCollection(this.topNonAlcoholicDrinkItems, 
				_dataLoaderService.GetDetailedDrinkItemsByAlcoholType(
					restaurantId, false, dateRange.StartDate, dateRange.EndDate, 5, true));
			UpdateDetailedCollection(this.bottomNonAlcoholicDrinkItems, 
				_dataLoaderService.GetDetailedDrinkItemsByAlcoholType(
					restaurantId, false, dateRange.StartDate, dateRange.EndDate, 5, false));

			// Alkoholdrycker
			UpdateDetailedCollection(this.topAlcoholicDrinkItems, 
				_dataLoaderService.GetDetailedDrinkItemsByAlcoholType(
					restaurantId, true, dateRange.StartDate, dateRange.EndDate, 5, true));
			UpdateDetailedCollection(this.bottomAlcoholicDrinkItems, 
				_dataLoaderService.GetDetailedDrinkItemsByAlcoholType(
					restaurantId, true, dateRange.StartDate, dateRange.EndDate, 5, false));

			// Servitörsförsäljning
			var waiterSalesData = _dataLoaderService.GetSalesPerWaiter(restaurantId, dateRange.StartDate, dateRange.EndDate);
			this.waiterSales.Clear();
			foreach (var sale in waiterSalesData)
			{
				this.waiterSales.Add(new WaiterSalesStatistic
				{
					WaiterName = sale.Key,
					TotalSales = sale.Value
				});
			}

			// Servitörsförsäljning med dricks
			var waiterSalesAndTipsData = _dataLoaderService.GetSalesAndTipsPerWaiter(restaurantId, dateRange.StartDate, dateRange.EndDate);
			this.waiterSalesAndTips.Clear();
			foreach (var sale in waiterSalesAndTipsData)
			{
				this.waiterSalesAndTips.Add(new WaiterSalesAndTipsStatistic
				{
					WaiterName = sale.Key,
					TotalSales = sale.Value.TotalSales,
					TotalTips = sale.Value.TotalTips
				});
			}
		}

		private void UpdateCollection(ObservableCollection<MenuItemStatistic> collection, Dictionary<string, int> data)
		{
			collection.Clear();
			foreach (var item in data)
			{
				collection.Add(new MenuItemStatistic
				{
					ItemName = item.Key,
					SoldCount = item.Value,
					PricePerUnit = 0,
					VATPerUnit = 0
				});
			}
		}

		private void UpdateDetailedCollection(ObservableCollection<MenuItemStatistic> collection, List<Datalayer.Repositories.Interfaces.MenuItemDetailedStatistic> data)
		{
			collection.Clear();
			foreach (var item in data)
			{
				collection.Add(new MenuItemStatistic
				{
					ItemName = item.ItemName,
					SoldCount = item.SoldCount,
					PricePerUnit = item.PricePerUnit,
					VATPerUnit = item.VATPerUnit
				});
			}
		}

		// ==================== CHART UPDATES (using ChartBuilderService) ====================

		private void UpdateAllCharts(int restaurantId, (DateOnly? StartDate, DateOnly? EndDate) dateRange)
		{
			UpdateChart(restaurantId, dateRange);
			UpdateSalesOverviewChart(restaurantId, dateRange);
			UpdateProductSalesChart(restaurantId, dateRange);
			UpdateOccupancyChart(restaurantId, dateRange);
		}

		private void UpdateChart(int restaurantId, (DateOnly? StartDate, DateOnly? EndDate) dateRange)
		{
			bool showPerHour = this.selectedFilter == TimeFilter.Today;
			var today = DateOnly.FromDateTime(DateTime.Today);

			if (showPerHour)
			{
				var bookingsData = ShowBookings ? TimeFilterHelper.FillMissingHours(_dataLoaderService.GetBookingsPerHour(restaurantId, today)) : null;
				var foodData = ShowFoodSales ? TimeFilterHelper.FillMissingHours(_dataLoaderService.GetFoodSalesPerHour(restaurantId, today)) : null;
				var drinkData = ShowDrinkSales ? TimeFilterHelper.FillMissingHours(_dataLoaderService.GetDrinkSalesPerHour(restaurantId, today)) : null;

				ChartModel = _chartBuilder.CreateTrendChart(true, bookingsData, foodData, drinkData);
			}
			else
			{
				var bookingsData = ShowBookings ? TimeFilterHelper.FillMissingDates(_dataLoaderService.GetBookingsPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate), dateRange) : null;
				var foodData = ShowFoodSales ? TimeFilterHelper.FillMissingDates(_dataLoaderService.GetMenuItemSalesPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate, MenuItem.MenuItemCategory.Middag, MenuItem.MenuItemCategory.Lunch), dateRange) : null;
				var drinkData = ShowDrinkSales ? TimeFilterHelper.FillMissingDates(_dataLoaderService.GetMenuItemSalesPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate, MenuItem.MenuItemCategory.Dryck), dateRange) : null;

				ChartModel = _chartBuilder.CreateTrendChart(false, null, null, null, bookingsData, foodData, drinkData);
			}
		}

		private void UpdateSalesOverviewChart(int restaurantId, (DateOnly? StartDate, DateOnly? EndDate) dateRange)
		{
			bool showPerHour = this.selectedFilter == TimeFilter.Today;
			var today = DateOnly.FromDateTime(DateTime.Today);

			if (showPerHour)
			{
				var salesPerHour = TimeFilterHelper.FillMissingHours(_dataLoaderService.GetTotalSalesAmountPerHour(restaurantId, today));
				SalesOverviewChartModel = _chartBuilder.CreateSalesOverviewChart(true, salesPerHour);
			}
			else
			{
				var salesPerDay = TimeFilterHelper.FillMissingDates(_dataLoaderService.GetTotalSalesAmountPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate), dateRange);
				SalesOverviewChartModel = _chartBuilder.CreateSalesOverviewChart(false, null, salesPerDay);
			}
		}

		private void UpdateProductSalesChart(int restaurantId, (DateOnly? StartDate, DateOnly? EndDate) dateRange)
		{
			bool showPerHour = this.selectedFilter == TimeFilter.Today;
			var today = DateOnly.FromDateTime(DateTime.Today);

			if (showPerHour)
			{
				var foodData = ShowFood ? TimeFilterHelper.FillMissingHours(_dataLoaderService.GetFoodSalesAmountPerHour(restaurantId, today)) : null;
				var alcoholicData = ShowAlcoholic ? TimeFilterHelper.FillMissingHours(_dataLoaderService.GetAlcoholicDrinkSalesAmountPerHour(restaurantId, today)) : null;
				var nonAlcoholicData = ShowNonAlcoholic ? TimeFilterHelper.FillMissingHours(_dataLoaderService.GetNonAlcoholicDrinkSalesAmountPerHour(restaurantId, today)) : null;

				ProductSalesChartModel = _chartBuilder.CreateProductSalesChart(true, foodData, alcoholicData, nonAlcoholicData);
			}
			else
			{
				var foodData = ShowFood ? TimeFilterHelper.FillMissingDates(_dataLoaderService.GetFoodSalesAmountPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate), dateRange) : null;
				var alcoholicData = ShowAlcoholic ? TimeFilterHelper.FillMissingDates(_dataLoaderService.GetAlcoholicDrinkSalesAmountPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate), dateRange) : null;
				var nonAlcoholicData = ShowNonAlcoholic ? TimeFilterHelper.FillMissingDates(_dataLoaderService.GetNonAlcoholicDrinkSalesAmountPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate), dateRange) : null;

				ProductSalesChartModel = _chartBuilder.CreateProductSalesChart(false, null, null, null, foodData, alcoholicData, nonAlcoholicData);
			}
		}

		private void UpdateOccupancyChart(int restaurantId, (DateOnly? StartDate, DateOnly? EndDate) dateRange)
		{
			bool showPerHour = this.selectedFilter == TimeFilter.Today;
			var today = DateOnly.FromDateTime(DateTime.Today);

			if (showPerHour)
			{
				var bookingsData = ShowBookingsOccupancy ? TimeFilterHelper.FillMissingHours(_dataLoaderService.GetBookingsPerHour(restaurantId, today)) : null;
				var tablesData = ShowTables ? TimeFilterHelper.FillMissingHours(_dataLoaderService.GetTablesPerHour(restaurantId, today)) : null;
				var guestsData = ShowGuests ? TimeFilterHelper.FillMissingHours(_dataLoaderService.GetGuestsPerHour(restaurantId, today)) : null;

				OccupancyChartModel = _chartBuilder.CreateOccupancyChart(true, bookingsData, tablesData, guestsData);
			}
			else
			{
				var bookingsData = ShowBookingsOccupancy ? TimeFilterHelper.FillMissingDates(_dataLoaderService.GetBookingsPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate), dateRange) : null;
				var tablesData = ShowTables ? TimeFilterHelper.FillMissingDates(_dataLoaderService.GetTablesPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate), dateRange) : null;
				var guestsData = ShowGuests ? TimeFilterHelper.FillMissingDates(_dataLoaderService.GetGuestsPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate), dateRange) : null;

				OccupancyChartModel = _chartBuilder.CreateOccupancyChart(false, null, null, null, bookingsData, tablesData, guestsData);
			}
		}

		private void UpdateFilterDescription()
		{
			this.filterDescription = this.selectedFilter switch
			{
				TimeFilter.Today => "Dagens statistik",
				TimeFilter.ThisWeek => "Denna veckan",
				TimeFilter.ThisMonth => "Denna månaden",
				TimeFilter.SpecificMonth when this.selectedMonth != null => $"{this.selectedMonth.DisplayName}",
				_ => "Idag"
			};
		}

		// ==================== COMMANDS ====================

		[RelayCommand]
		private void SetFilterToday()
		{
			this.selectedFilter = TimeFilter.Today;
			this.selectedMonth = null;
			RefreshStatistics();
		}

		[RelayCommand]
		private void SetFilterThisWeek()
		{
			this.selectedFilter = TimeFilter.ThisWeek;
			this.selectedMonth = null;
			RefreshStatistics();
		}

		[RelayCommand]
		private void SetFilterThisMonth()
		{
			this.selectedFilter = TimeFilter.ThisMonth;
			this.selectedMonth = null;
			RefreshStatistics();
		}

		[RelayCommand]
		private void OpenMonthSelector()
		{
			this.selectedFilter = TimeFilter.SpecificMonth;
			
			if (this.selectedMonth == null && this.availableMonths.Count > 0)
			{
				this.selectedMonth = this.availableMonths[0];
			}
			
			RefreshStatistics();
		}

		// ==================== PROPERTY CHANGED HANDLERS ====================

		protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
		{
			base.OnPropertyChanged(e);

			if (_currentRestaurantManager?.Restaurant == null) return;

			var restaurantId = _currentRestaurantManager.Restaurant.RestaurantId;
			var dateRange = TimeFilterHelper.GetDateRangeFromFilter(
				this.selectedFilter, 
				this.selectedMonth?.Year, 
				this.selectedMonth?.Month);

			// Uppdatera när månadsval ändras
			if (e.PropertyName == nameof(SelectedMonth) && this.selectedMonth != null)
			{
				this.selectedFilter = TimeFilter.SpecificMonth;
				RefreshStatistics();
			}
			// Uppdatera trendanalys när checkboxar ändras
			else if (e.PropertyName == nameof(ShowBookings) || 
					 e.PropertyName == nameof(ShowFoodSales) || 
					 e.PropertyName == nameof(ShowDrinkSales))
			{
				UpdateChart(restaurantId, dateRange);
			}
			// Uppdatera produktförsäljning när checkboxar ändras
			else if (e.PropertyName == nameof(ShowFood) ||
					 e.PropertyName == nameof(ShowAlcoholic) ||
					 e.PropertyName == nameof(ShowNonAlcoholic))
			{
				UpdateProductSalesChart(restaurantId, dateRange);
			}
			// Uppdatera beläggning för gäster/bord/bokningar
			else if (e.PropertyName == nameof(ShowGuests) ||
					 e.PropertyName == nameof(ShowTables) ||
					 e.PropertyName == nameof(ShowBookingsOccupancy))
			{
				UpdateOccupancyChart(restaurantId, dateRange);
			}
		}
	}

	// ==================== HELPER CLASSES ====================

	public class StaffBookingStatistic
	{
		public string StaffName { get; set; } = string.Empty;
		public int BookingCount { get; set; }
	}

	public class MenuItemStatistic
	{
		public string ItemName { get; set; } = string.Empty;
		public int SoldCount { get; set; }
		public decimal PricePerUnit { get; set; }
		public decimal VATPerUnit { get; set; }
		
		public decimal TotalCost => PricePerUnit * SoldCount;
		public decimal TotalVAT => VATPerUnit * SoldCount;
		
		public string FormattedTotalCost => $"{TotalCost:N2} kr";
		public string FormattedTotalVAT => $"{TotalVAT:N2} kr";
		public string FormattedPricePerUnit => $"{PricePerUnit:N2} kr";
		public string FormattedVATPerUnit => $"{VATPerUnit:N2} kr";
	}

	public class WaiterSalesStatistic
	{
		public string WaiterName { get; set; } = string.Empty;
		public decimal TotalSales { get; set; }
		public string FormattedSales => $"{TotalSales:N2} kr";
	}

	public class WaiterSalesAndTipsStatistic
	{
		public string WaiterName { get; set; } = string.Empty;
		public decimal TotalSales { get; set; }
		public decimal TotalTips { get; set; }

		public decimal GrandTotal => TotalSales + TotalTips;

		public string FormattedSales => $"{TotalSales:N2} kr";
		public string FormattedTips => $"{TotalTips:N2} kr";
		public string FormattedGrandTotal => $"{GrandTotal:N2} kr";
	}

	public class MonthOption
	{
		public int Year { get; set; }
		public int Month { get; set; }
		public string DisplayName { get; set; } = string.Empty;
		public TimeFilter FilterType { get; set; } = TimeFilter.SpecificMonth;
		public bool IsEnabled { get; set; } = true;
	}
}
